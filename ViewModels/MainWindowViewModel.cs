using pr2.Models;
using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;

namespace pr2.ViewModels
{
    public class MainWindowViewModel : ViewModelBase, INotifyPropertyChanged
    {
        private string _input;
        private string _resultText;
        private string _errorMessage;

        private readonly DatabaseService _db = new DatabaseService();

        public string Input
        {
            get => _input;
            set { _input = value; OnPropertyChanged(); }
        }

        public string ResultText
        {
            get => _resultText;
            set { _resultText = value; OnPropertyChanged(); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public void OnCalculate()
        {
            ErrorMessage = string.Empty; 

            try
            {
                var dataTable = new DataTable();
                var computedResult = dataTable.Compute(Input, "").ToString();

                ResultText = computedResult;

                _db.SaveResult(Input, computedResult);
            }
            catch (Exception ex)
            {
                ErrorMessage = "Помилка! You Are Debile ?. Деталі: " + ex.Message;
            }
        }

        public new event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}