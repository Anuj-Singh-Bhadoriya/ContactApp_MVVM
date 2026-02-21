using System;
using System.Collections.Generic;
using System.Security.RightsManagement;
using System.Text;
using System.Windows.Input;

namespace ContactApp_WPF.ViewModel
{
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canexecute;
        public RelayCommand(Action execute, Func<bool> canExecute = null) 
        {
            _canexecute = canExecute;
            _execute = execute;

        }
       

         bool ICommand.CanExecute(object? parameter)
        {
           return _canexecute == null || _canexecute();
        }

         void ICommand.Execute(object? parameter)
        {
            _execute();
        }
        public event EventHandler CanExecuteChanged;
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
