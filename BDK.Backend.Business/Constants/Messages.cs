using System.Net.NetworkInformation;

namespace BDK.Backend.Business
{
    public static class Messages
    {
        public const string UserNotFound = "Kullanıcı bulunamadı";
        public const string SuccessfulLogin = "Sisteme giriş yapıldı";
        public const string AccessTokenCreated = "Access token başarıyla oluşturuldu";
        public const string UserRegistered = "Kullanıcı kaydedildi";
        public const string PhoneFormatError = "Lütfen telefon numaranızı doğru formatta girin.";
        public const string TenantVknAlreadyExists = "Firma vergi veya TC kimlik numarası zaten mevcut";
        public const string PasswordFormatError = "Şifreniz en az 6 karakter olmalı ve içerisinde en az bir küçük, bir büyük ve bir rakam içermelidir.";
        public const string EmptyError = "Boş bırakılan alanları kontrol edin.";
        public const string CreatePassword = "Lütfen tarafınıza iletilen mail üzerinden şifrenizi oluşturunuz";
        public const string PasswordError = "Şifre hatalı";
        public const string RecordBeingUsed = "Bu kayıt kullanılıyor. Silinemez.";
        public const string CannotBePassive = "Bu kayıt kullanılıyor. Pasif edilmez.";
    }
}
