namespace Common
{
    public class SessionManager
    {
        #region Initialization

        private SessionManager() { }
        private static readonly SessionManager _instance = new SessionManager();

        #endregion

        #region Proprety

        public static SessionManager Instance { get { return _instance; } }
        public int CurrentSessionTimeout
        {
            get
            {
                return 20;
            }
        }

        #endregion
    }
}
