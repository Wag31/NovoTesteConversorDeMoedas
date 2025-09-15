using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using NovoTesteConversorDeMoedas.Models;

namespace NovoTesteConversorDeMoedas.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private decimal _valor;
        private decimal _resultado;
        private CurrencyRate _moedaSelecionada;

        public ObservableCollection<CurrencyRate> Moedas { get; set; }

        public decimal Valor
        {
            get => _valor;
            set
            {
                _valor = value;
                OnPropertyChanged();
            }
        }

        public decimal Resultado
        {
            get => _resultado;
            set
            {
                _resultado = value;
                OnPropertyChanged();
            }
        }

        public CurrencyRate MoedaSelecionada
        {
            get => _moedaSelecionada;
            set
            {
                _moedaSelecionada = value;
                OnPropertyChanged();
            }
        }

        public ICommand ConverterCommand { get; }

        public MainViewModel()
        {
            // Lista de moedas disponíveis
            Moedas = new ObservableCollection<CurrencyRate>
            {
                new CurrencyRate { Code = "BRL", RateToBRL = 1.0m },
                new CurrencyRate { Code = "USD", RateToBRL = 5.60m },
                new CurrencyRate { Code = "EUR", RateToBRL = 6.10m },
                new CurrencyRate { Code = "JPY", RateToBRL = 0.038m }
            };

            ConverterCommand = new Command(Converter);
        }

        private void Converter()
        {
            if (MoedaSelecionada != null)
                Resultado = Valor * MoedaSelecionada.RateToBRL;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
