namespace Common
{
    public class SessionManager : ISessionManager
    {
        public int CurrentSessionTimeout { get; }

        public SessionManager()
        {
            CurrentSessionTimeout = 20;
        }

        public SessionManager(IAppSettings? settings)
        {
            CurrentSessionTimeout = settings == null ? 20 : settings.GetIntValue("SessionTimeout", 20);
        }
    }
}
