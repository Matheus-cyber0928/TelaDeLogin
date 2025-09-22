using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace TelaDeLogin.ViewModel
{
    public partial class MainViewModel : INotifyPropertyChanged
    {
        private string usuario;
        private string senha;
        private string mensagem;
        private string mensagemCor;
        private string horaLogin;

        public string Usuario
        {
            get => usuario;
            set
            {
                usuario = value;
                OnPropertyChanged();
            }
        }

        public string Senha
        {
            get => senha;
            set
            {
                senha = value;
                OnPropertyChanged();
            }
        }
        public string Mensagem
            {
            get => mensagem;
            set
            {
                mensagem = value;
                OnPropertyChanged();
            }
        }
        public string MensagemCor
        {
            get => mensagemCor;
            set
            {
                mensagemCor = value;
                OnPropertyChanged();
            }
        }

        public ICommand EntryCommand { get; }

        public MainViewModel()
        {
            EntryCommand = new Command(ExecutarLogin);
        }

        public void ExecutarLogin()
        {
            if (Usuario == "admin" && Senha == "1234")
            {
                MensagemCor = Colors.Green.ToHex();
                string horaLogin = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                Mensagem = $"Login realizado com sucesso em {horaLogin}.";
            }
            else
            {
                Mensagem = "Usuário ou senha incorretos.";
                MensagemCor = Colors.Red.ToHex();
            }
        }
        
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string PropertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropertyName));
        }
    }
}
