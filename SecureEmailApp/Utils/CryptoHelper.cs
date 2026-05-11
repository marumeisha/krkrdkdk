using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SecureEmailApp.Utils;

public static class CryptoHelper
{
    private const string BeginMarker = "-----BEGIN SECUREEMAIL-----";
    private const string EndMarker = "-----END SECUREEMAIL-----";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public sealed record SecureAttachmentEnvelope
    {
        public string FileName { get; init; } = "";
        public string ContentType { get; init; } = "application/octet-stream";
        public bool IsBodyFile { get; init; } = false;

        public string EncryptedAesKeyB64 { get; init; } = "";
        public string NonceB64 { get; init; } = "";
        public string TagB64 { get; init; } = "";
        public string CiphertextB64 { get; init; } = "";
    }

    public sealed record SecureEmailEnvelope
    {
        public string Version { get; init; } = "1";
        public string ContentEncryption { get; init; } = "AES-256-GCM";
        public string KeyEncryption { get; init; } = "RSA-OAEP-SHA256";
        public string SignatureAlgorithm { get; init; } = "RSA-PSS-SHA256";

        public string EncryptedAesKeyB64 { get; init; } = "";
        public string NonceB64 { get; init; } = "";
        public string TagB64 { get; init; } = "";
        public string CiphertextB64 { get; init; } = "";

        public string SignatureB64 { get; init; } = "";
        public string SenderPublicKeyPem { get; init; } = "";

        public SecureAttachmentEnvelope[]? Attachments { get; init; }
    }

    public sealed record AttachmentPlain(string FileName, string ContentType, byte[] Content);

    public sealed record DecryptedAttachment(string FileName, string ContentType, byte[] Content);

    public sealed record DecryptResult(
        bool Success,
        string Plaintext,
        bool SignatureValid,
        IReadOnlyList<DecryptedAttachment> Attachments,
        string Error
    );

    public static string CreateEncryptedSignedBody(string plaintext, RSA recipientPublicKey, RSA senderPrivateKey, string senderPublicKeyPem)
    {
        var plaintextBytes = Encoding.UTF8.GetBytes(plaintext);

        var signature = senderPrivateKey.SignData(
            plaintextBytes,
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pss);

        var aesKey = RandomNumberGenerator.GetBytes(32);
        var nonce = RandomNumberGenerator.GetBytes(12);

        var ciphertext = new byte[plaintextBytes.Length];
        var tag = new byte[16];

        using (var aes = new AesGcm(aesKey, 16))
        {
            aes.Encrypt(nonce, plaintextBytes, ciphertext, tag);
        }

        var encAesKey = recipientPublicKey.Encrypt(aesKey, RSAEncryptionPadding.OaepSHA256);

        var envelope = new SecureEmailEnvelope
        {
            EncryptedAesKeyB64 = Convert.ToBase64String(encAesKey),
            NonceB64 = Convert.ToBase64String(nonce),
            TagB64 = Convert.ToBase64String(tag),
            CiphertextB64 = Convert.ToBase64String(ciphertext),
            SignatureB64 = Convert.ToBase64String(signature),
            SenderPublicKeyPem = senderPublicKeyPem,
        };

        var json = JsonSerializer.Serialize(envelope, JsonOptions);

        return $"{BeginMarker}\r\n{json}\r\n{EndMarker}";
    }

    public static string CreateEncryptedSignedBody(
        string plaintext,
        RSA recipientPublicKey,
        RSA senderPrivateKey,
        string senderPublicKeyPem,
        IReadOnlyList<AttachmentPlain> attachments)
    {
        if (attachments is null || attachments.Count == 0)
        {
            return CreateEncryptedSignedBody(plaintext, recipientPublicKey, senderPrivateKey, senderPublicKeyPem);
        }

        var plaintextBytes = Encoding.UTF8.GetBytes(plaintext);

        // Encrypt body as a special attachment marked with IsBodyFile=true
        var encryptedAttachments = new List<SecureAttachmentEnvelope>();
        var decryptedAttachmentsForSig = new List<DecryptedAttachment>();

        // Create body file (body.txt)
        var bodyAttachment = new AttachmentPlain("body.txt", "text/plain", plaintextBytes);
        var bodyAesKey = RandomNumberGenerator.GetBytes(32);
        var bodyNonce = RandomNumberGenerator.GetBytes(12);
        var bodyCiphertext = new byte[plaintextBytes.Length];
        var bodyTag = new byte[16];

        using (var aes = new AesGcm(bodyAesKey, 16))
        {
            aes.Encrypt(bodyNonce, plaintextBytes, bodyCiphertext, bodyTag);
        }

        var encBodyAesKey = recipientPublicKey.Encrypt(bodyAesKey, RSAEncryptionPadding.OaepSHA256);

        encryptedAttachments.Add(new SecureAttachmentEnvelope
        {
            FileName = "body.txt",
            ContentType = "text/plain",
            IsBodyFile = true,
            EncryptedAesKeyB64 = Convert.ToBase64String(encBodyAesKey),
            NonceB64 = Convert.ToBase64String(bodyNonce),
            TagB64 = Convert.ToBase64String(bodyTag),
            CiphertextB64 = Convert.ToBase64String(bodyCiphertext)
        });

        decryptedAttachmentsForSig.Add(new DecryptedAttachment("body.txt", "text/plain", plaintextBytes));

        // Encrypt other attachments
        foreach (var a in attachments)
        {
            var aesKey = RandomNumberGenerator.GetBytes(32);
            var nonce = RandomNumberGenerator.GetBytes(12);
            var ciphertext = new byte[a.Content.Length];
            var tag = new byte[16];

            using (var aes = new AesGcm(aesKey, 16))
            {
                aes.Encrypt(nonce, a.Content, ciphertext, tag);
            }

            var encAesKey = recipientPublicKey.Encrypt(aesKey, RSAEncryptionPadding.OaepSHA256);

            encryptedAttachments.Add(new SecureAttachmentEnvelope
            {
                FileName = a.FileName,
                ContentType = string.IsNullOrWhiteSpace(a.ContentType) ? "application/octet-stream" : a.ContentType,
                IsBodyFile = false,
                EncryptedAesKeyB64 = Convert.ToBase64String(encAesKey),
                NonceB64 = Convert.ToBase64String(nonce),
                TagB64 = Convert.ToBase64String(tag),
                CiphertextB64 = Convert.ToBase64String(ciphertext)
            });

            decryptedAttachmentsForSig.Add(new DecryptedAttachment(
                a.FileName,
                string.IsNullOrWhiteSpace(a.ContentType) ? "application/octet-stream" : a.ContentType,
                a.Content));
        }

        // Signature over plaintext + all attachments (including body.txt)
        var sigPayload = BuildSignaturePayload(plaintext, decryptedAttachmentsForSig);
        var signature = senderPrivateKey.SignData(sigPayload, HashAlgorithmName.SHA256, RSASignaturePadding.Pss);

        // For envelope body, put a placeholder (empty) since body is now in attachments
        var placeholderKey = RandomNumberGenerator.GetBytes(32);
        var placeholderNonce = RandomNumberGenerator.GetBytes(12);
        var placeholderCiphertext = new byte[0];
        var placeholderTag = new byte[16];

        using (var aes = new AesGcm(placeholderKey, 16))
        {
            aes.Encrypt(placeholderNonce, new byte[0], placeholderCiphertext, placeholderTag);
        }

        var encPlaceholderKey = recipientPublicKey.Encrypt(placeholderKey, RSAEncryptionPadding.OaepSHA256);

        var envelope = new SecureEmailEnvelope
        {
            Version = "2",
            EncryptedAesKeyB64 = Convert.ToBase64String(encPlaceholderKey),
            NonceB64 = Convert.ToBase64String(placeholderNonce),
            TagB64 = Convert.ToBase64String(placeholderTag),
            CiphertextB64 = Convert.ToBase64String(placeholderCiphertext),
            SignatureB64 = Convert.ToBase64String(signature),
            SenderPublicKeyPem = senderPublicKeyPem,
            Attachments = encryptedAttachments.ToArray()
        };

        var json = JsonSerializer.Serialize(envelope, JsonOptions);
        return $"{BeginMarker}\r\n{json}\r\n{EndMarker}";
    }

    public static bool LooksLikeSecureEmail(string bodyText)
        => bodyText.Contains(BeginMarker, StringComparison.Ordinal) && bodyText.Contains(EndMarker, StringComparison.Ordinal);

    public static DecryptResult TryDecryptAndVerify(string bodyText, RSA recipientPrivateKey)
    {
        try
        {
            if (!TryExtractEnvelopeJson(bodyText, out var json, out var extractError))
            {
                return new DecryptResult(false, "", false, Array.Empty<DecryptedAttachment>(), extractError);
            }

            var envelope = JsonSerializer.Deserialize<SecureEmailEnvelope>(json);
            if (envelope is null)
            {
                return new DecryptResult(false, "", false, Array.Empty<DecryptedAttachment>(), "无法解析加密信封(JSON)。");
            }

            var encAesKey = Convert.FromBase64String(envelope.EncryptedAesKeyB64);
            var nonce = Convert.FromBase64String(envelope.NonceB64);
            var tag = Convert.FromBase64String(envelope.TagB64);
            var ciphertext = Convert.FromBase64String(envelope.CiphertextB64);
            var signature = Convert.FromBase64String(envelope.SignatureB64);

            var aesKey = recipientPrivateKey.Decrypt(encAesKey, RSAEncryptionPadding.OaepSHA256);

            var plaintextBytes = new byte[ciphertext.Length];
            using (var aes = new AesGcm(aesKey, 16))
            {
                aes.Decrypt(nonce, ciphertext, tag, plaintextBytes);
            }

            var plaintext = Encoding.UTF8.GetString(plaintextBytes);

            var decryptedAttachments = new List<DecryptedAttachment>();
            var bodyFileAttachments = new List<DecryptedAttachment>();  // Track body file separately

            if (envelope.Attachments is { Length: > 0 })
            {
                foreach (var a in envelope.Attachments)
                {
                    var aEncKey = Convert.FromBase64String(a.EncryptedAesKeyB64);
                    var aNonce = Convert.FromBase64String(a.NonceB64);
                    var aTag = Convert.FromBase64String(a.TagB64);
                    var aCipher = Convert.FromBase64String(a.CiphertextB64);

                    var aKey = recipientPrivateKey.Decrypt(aEncKey, RSAEncryptionPadding.OaepSHA256);
                    var aPlain = new byte[aCipher.Length];
                    using (var aesAtt = new AesGcm(aKey, 16))
                    {
                        aesAtt.Decrypt(aNonce, aCipher, aTag, aPlain);
                    }

                    var attachment = new DecryptedAttachment(
                        a.FileName,
                        string.IsNullOrWhiteSpace(a.ContentType) ? "application/octet-stream" : a.ContentType,
                        aPlain);

                    // Check if this is the body file
                    if (a.IsBodyFile)
                    {
                        // Use body file content as plaintext
                        plaintext = Encoding.UTF8.GetString(aPlain);
                        bodyFileAttachments.Add(attachment);
                    }
                    else
                    {
                        decryptedAttachments.Add(attachment);
                    }
                }
            }

            // For signature verification: include body file in attachments list
            var allAttachmentsForSig = new List<DecryptedAttachment>(bodyFileAttachments);
            allAttachmentsForSig.AddRange(decryptedAttachments);

            var signatureValid = false;
            if (!string.IsNullOrWhiteSpace(envelope.SenderPublicKeyPem))
            {
                using var senderRsa = RSA.Create();
                senderRsa.ImportFromPem(envelope.SenderPublicKeyPem);

                var version = envelope.Version?.Trim();
                if (string.Equals(version, "2", StringComparison.Ordinal))
                {
                    var payload = BuildSignaturePayload(plaintext, allAttachmentsForSig);
                    signatureValid = senderRsa.VerifyData(payload, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pss);
                }
                else
                {
                    signatureValid = senderRsa.VerifyData(
                        Encoding.UTF8.GetBytes(plaintext),
                        signature,
                        HashAlgorithmName.SHA256,
                        RSASignaturePadding.Pss);
                }
            }

            return new DecryptResult(true, plaintext, signatureValid, decryptedAttachments, "");
        }
        catch (CryptographicException ex)
        {
            return new DecryptResult(false, "", false, Array.Empty<DecryptedAttachment>(), $"加解密失败: {ex.Message}");
        }
        catch (Exception ex)
        {
            return new DecryptResult(false, "", false, Array.Empty<DecryptedAttachment>(), $"处理失败: {ex.Message}");
        }
    }

    private static byte[] BuildSignaturePayload(string plaintext, IReadOnlyList<DecryptedAttachment> attachments)
    {
        using var ms = new MemoryStream();

        var textBytes = Encoding.UTF8.GetBytes(plaintext);
        ms.Write(textBytes, 0, textBytes.Length);

        if (attachments is null || attachments.Count == 0)
        {
            return ms.ToArray();
        }

        using var sha256 = SHA256.Create();

        foreach (var a in attachments)
        {
            var nameBytes = Encoding.UTF8.GetBytes(a.FileName ?? "");
            ms.Write(nameBytes, 0, nameBytes.Length);
            ms.WriteByte(0);

            var hash = sha256.ComputeHash(a.Content);
            ms.Write(hash, 0, hash.Length);
        }

        return ms.ToArray();
    }

    private static bool TryExtractEnvelopeJson(string bodyText, out string json, out string error)
    {
        json = "";
        error = "";

        var beginIndex = bodyText.IndexOf(BeginMarker, StringComparison.Ordinal);
        var endIndex = bodyText.IndexOf(EndMarker, StringComparison.Ordinal);

        if (beginIndex < 0 || endIndex < 0 || endIndex <= beginIndex)
        {
            error = "未找到安全邮件信封标记。";
            return false;
        }

        var jsonStart = beginIndex + BeginMarker.Length;
        var jsonLength = endIndex - jsonStart;
        if (jsonLength <= 0)
        {
            error = "安全邮件信封内容为空。";
            return false;
        }

        json = bodyText.Substring(jsonStart, jsonLength).Trim();
        return true;
    }
}
