using ValidatorsLib;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Autorization.Views;

namespace Autorization.ViewModels
{
    public class RegistrationViewModel : INotifyPropertyChanged
    {
        private string _age;
        private string _password;

        public string Age
        {
            get => _age;
            set { _age = value; Validate(); OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; Validate(); OnPropertyChanged(); }
        }

        public ObservableCollection<string> AgeErrors { get; } = new ObservableCollection<string>();
        public ObservableCollection<string> PasswordErrors { get; } = new ObservableCollection<string>();
        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        private Brush _statusColor = Brushes.Black;
        public Brush StatusColor
        {
            get => _statusColor;
            set { _statusColor = value; OnPropertyChanged(); }
        }

        public bool CanRegister => AgeErrors.Count == 0 && PasswordErrors.Count == 0
                                && !string.IsNullOrWhiteSpace(Age)
                                && !string.IsNullOrWhiteSpace(Password);

        public ICommand RegisterCommand => new RelayCommand(_ => Register());

        private void Validate()
        {
            var ageResult = AgeValidator.Validate(Age);
            AgeErrors.Clear();
            foreach (var error in ageResult.Errors)
                AgeErrors.Add(error);

            var passResult = PasswordValidator.Validate(Password);
            PasswordErrors.Clear();
            foreach (var error in passResult.Errors)
                PasswordErrors.Add(error);

            UpdateStatus();
            OnPropertyChanged(nameof(CanRegister));
        }

        private void UpdateStatus()
        {
            if (AgeErrors.Count > 0 || PasswordErrors.Count > 0)
            {
                StatusMessage = "Please fix the errors!";
                StatusColor = Brushes.Red;
            }
            else if (!string.IsNullOrWhiteSpace(Age) && !string.IsNullOrWhiteSpace(Password))
            {
                StatusMessage = "Ready for registration!";
                StatusColor = Brushes.Green;
            }
            else
            {
                StatusMessage = "Please fill in all fields";
                StatusColor = Brushes.Black;
            }
        }

        private void Register()
        {
            PositiveResponseWnd positiveResponseWnd = new PositiveResponseWnd();
            positiveResponseWnd.Show();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);
        public void Execute(object parameter) => _execute(parameter);
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
