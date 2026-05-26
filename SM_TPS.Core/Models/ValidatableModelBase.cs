using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SM_TPS.Core.Models
{
    /// <summary>
    /// Abstract base class for all domain models.
    /// Implements both INotifyPropertyChanged (for data binding)
    /// and INotifyDataErrorInfo (for visual validation feedback in the UI).
    /// </summary>
    public abstract class ValidatableModelBase : INotifyPropertyChanged, INotifyDataErrorInfo
    {
        // ─── INotifyPropertyChanged ───────────────────────────────────────────────

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        // ─── INotifyDataErrorInfo ─────────────────────────────────────────────────

        private readonly Dictionary<string, List<string>> _errors = new();

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        /// <summary>True if any property currently holds a validation error.</summary>
        public bool HasErrors => _errors.Count > 0;

        public IEnumerable GetErrors(string? propertyName)
        {
            if (propertyName is null) return _errors.Values;
            return _errors.TryGetValue(propertyName, out var errs) ? errs : Array.Empty<string>();
        }

        /// <summary>Adds a validation error for the given property and fires the ErrorsChanged event.</summary>
        protected void AddError(string error, [CallerMemberName] string? propertyName = null)
        {
            if (propertyName is null) return;
            if (!_errors.ContainsKey(propertyName))
                _errors[propertyName] = new List<string>();

            if (!_errors[propertyName].Contains(error))
            {
                _errors[propertyName].Add(error);
                ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
                OnPropertyChanged(nameof(HasErrors));
            }
        }

        /// <summary>Clears all validation errors for the given property.</summary>
        protected void ClearErrors([CallerMemberName] string? propertyName = null)
        {
            if (propertyName is null) return;
            if (_errors.Remove(propertyName))
            {
                ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
                OnPropertyChanged(nameof(HasErrors));
            }
        }
    }
}
