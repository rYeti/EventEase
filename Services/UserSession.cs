using EventEase.Models;

namespace EventEase.Services
{
    public class UserSession
    {
        private string? _currentUserName;
        private string? _currentUserEmail;
        private HashSet<int> _registeredEventIds = new();

        public event Action? OnSessionChanged;

        public string? CurrentUserName
        {
            get => _currentUserName;
            set
            {
                if (_currentUserName != value)
                {
                    _currentUserName = value;
                    NotifySessionChanged();
                }
            }
        }

        public string? CurrentUserEmail
        {
            get => _currentUserEmail;
            set
            {
                if (_currentUserEmail != value)
                {
                    _currentUserEmail = value;
                    NotifySessionChanged();
                }
            }
        }

        public IReadOnlyCollection<int> RegisteredEventIds => _registeredEventIds.AsReadOnly();

        public bool IsUserLoggedIn => !string.IsNullOrEmpty(_currentUserName);

        public void RegisterForEvent(int eventId)
        {
            if (_registeredEventIds.Add(eventId))
            {
                NotifySessionChanged();
            }
        }

        public bool IsRegisteredForEvent(int eventId)
        {
            return _registeredEventIds.Contains(eventId);
        }

        public void ClearSession()
        {
            _currentUserName = null;
            _currentUserEmail = null;
            _registeredEventIds.Clear();
            NotifySessionChanged();
        }

        private void NotifySessionChanged()
        {
            OnSessionChanged?.Invoke();
        }
    }
}
