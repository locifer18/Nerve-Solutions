namespace Shared
{
    public static class Constants
    {
        public const int DefaultPort = 5000;
        public const string DefaultHost = "127.0.0.1";
        public const string EmptyResponse = "EMPTY";
        public const string Delimiter = "-";
        public const string DateTimeFormat = "dd-MM-yyyy HH:mm:ss";
        // AES encryption key & IV (256-bit key, 128-bit IV) - must be same on both sides
        public const string EncryptionKey = "N3RV3S0lut10nK3y12345678901234AB"; // 32 bytes
        public const string EncryptionIV  = "N3RV3IV12345678!";                 // 16 bytes
    }
}
