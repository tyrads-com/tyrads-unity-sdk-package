namespace TyrAds.Data
{
    public sealed class TyradsUserInfo
    {
        public string UserPhoneNumber { get; }
        public string UserEmail { get; }
        public string UserGroup { get; }
        public uint UserAge { get; }
        public UserGender UserGender { get; }

        public TyradsUserInfo(
            string userPhoneNumber = null,
            string userEmail = null,
            string userGroup = null,
            uint userAge = 0,
            UserGender userGender = UserGender.Undefined)
        {
            UserPhoneNumber = userPhoneNumber;
            UserEmail = userEmail;
            UserGroup = userGroup;
            UserAge = userAge;
            UserGender = userGender;
        }
    }
}
