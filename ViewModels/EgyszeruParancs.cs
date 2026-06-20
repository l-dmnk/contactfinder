using System;
using System.Windows.Input;

namespace nevjegykezelo.ViewModels
{
    public class EgyszeruParancs : ICommand
    {
        private readonly Action _vegrehajtas;
        private readonly Func<bool> _feltetel;

        public EgyszeruParancs(Action vegrehajtas, Func<bool> feltetel = null)
        {
            _vegrehajtas = vegrehajtas;
            _feltetel = feltetel;
        }

        public bool CanExecute(object parameter) => _feltetel == null || _feltetel();

        public void Execute(object parameter) => _vegrehajtas();

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
