using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace dz4_WPF
{
    public class EquationViewModel : INotifyPropertyChanged
    {
        private string _result = string.Empty;
        private string _a = string.Empty;
        private string _b = string.Empty;
        private string _c = string.Empty;

        public string Result
        {
            get => _result;
            set
            {
                _result = value;
                OnPropertyChanged();
            }
        }

        public string A
        {
            get => _a;
            set
            {
                _a = value;
                OnPropertyChanged();
            }
        }

        public string B
        {
            get => _b;
            set
            {
                _b = value;
                OnPropertyChanged();
            }
        }

        public string C
        {
            get => _c;
            set
            {
                _c = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand SolveCommand { get; }

        public EquationViewModel()
        {
            SolveCommand = new RelayCommand(param => Calculate());
        }

        private void Calculate()
        {
            Result = EquationModel.Solve(A, B, C);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}