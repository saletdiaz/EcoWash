using EcoWash.Models;
using EcoWash.Services;
using EcoWash.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

// EXAMEN
namespace EcoWash.ViewModels
{
    public class CrudClientesViewModel: BaseViewModel
    {
        #region atributos
        private List<Client> _listaClientes;
        private ObservableCollection<Client> _listaClientesVisibles;
        private Client _cliente;
        private Client _selected;
        #endregion
        #region propiedades
        public int Id
        {
            get { return _cliente.Id; }
            set { _cliente.Id = value; OnPropertyChanged(); }
        }
        public string FullName
        {
            get { return _cliente.FullName; }
            set { _cliente.FullName = value; OnPropertyChanged(); }
        }
        public string Address
        {
            get { return _cliente.Address; }
            set { _cliente.Address = value; OnPropertyChanged(); }
        }
        public string Phone
        {
            get { return _cliente.Phone; }
            set { _cliente.Phone = value; OnPropertyChanged(); }
        }

        public int Saldo
        {
            get { return _cliente.Saldo; }
            set { _cliente.Saldo = value; OnPropertyChanged(); }
        }
        
        public ObservableCollection<Client> ListaClientesVisibles
        {
            get => _listaClientesVisibles;
            set => SetProperty(ref _listaClientesVisibles, value);
        }
        public Client Selected
        {
            get => _selected;
            set => SetProperty(ref _selected, value);
        }

        #endregion
        #region constructores
        public ICommand CargarCommand { get; }
        public ICommand NuevoClienteCommand { get; }
        public ICommand GuardarClienteCommand { get; }
        public ICommand BorrarClienteCommand { get; }
        public ICommand SelectedItemChangedCommand { get; }

        public CrudClientesViewModel()
        {
            _listaClientes = new();
            _listaClientesVisibles = new();
            _cliente = new Client();
            _selected = new Client();

            ListaClientesVisibles = new ObservableCollection<Client>();

            //Inicializamos los comandos
            CargarCommand = new RelayCommand(PerformCargarClientes);
            NuevoClienteCommand = new RelayCommand(PerformNuevoCliente);
            GuardarClienteCommand = new RelayCommand(PerformGuardarCliente, CanExecuteBotones);
            BorrarClienteCommand = new RelayCommand(PerformBorrarCliente, CanExecuteBotones);

            SelectedItemChangedCommand = new RelayCommand(PerformSelectedItemChanged);

        }

        #endregion
        #region metodos
        private bool CanExecuteBotones(object? parameter)
        {
            //Debug.WriteLine("CanExecuteBotones");

            bool res = !string.IsNullOrWhiteSpace(FullName);
            return res;
        }
        private async void PerformCargarClientes(object? parameter = null)
        {
            // Abrimos una conexion con la BBDD
            var service = new ServiceClient();

            // Cargamos las estaciones desde la BBDD
            _listaClientes = await service.Listar();

            // Cargamos las estaciones en la ObservableCollection
            ListaClientesVisibles.Clear();
            foreach (var s in _listaClientes)
            {
                ListaClientesVisibles.Add(s);
            }
        }
        private void PerformNuevoCliente(object? parameter = null)
        {
            _cliente = new Client();
            Id = 0;
            FullName = string.Empty;
            Address = string.Empty; 
            Phone = string.Empty;
            Saldo = 0;
            //TiendaId

        }
        private async void PerformGuardarCliente(object? parameter = null)
        {

            // Si la tienda no tiene al menos una lavadora
            if (ListaClientesVisibles == null) { return; }

            // Nos conectamos a la BBDD
            var service = new ServiceClient();

            _cliente.FullName = FullName;
            _cliente.Address = Address;
            _cliente.Saldo = Saldo;
            _cliente.Phone = Phone;
            
            // Guardamos los cambios dependiendo de si es un nuevo usuario o una modificada
            if (Id == 0)
            {
                // Insertamos la nueva tienda
                var nuevoCliente = await service.Insertar(_cliente);
                Id = nuevoCliente.Id;
            }
            else
            {
                //Acutalizamos
                _cliente.Id = Id;
                var nuevaCliente = await service.Actualizar(_cliente);
            }
            PerformCargarClientes();
        }
        private async void PerformBorrarCliente(object? parameter = null)
        {
            // Nos conectamos a la BBDD
            var service = new ServiceClient();

            // Eliminamos la estacion seleccionada
            var clienteBorrado = await service.Borrar(Id);

            // Recargamos la lista
            PerformCargarClientes();
            PerformLimpiarClientes();
        }
        private void PerformSelectedItemChanged(object? parameter = null)
        {
            // Comprobamos que haya un objeto seleccionado
            if (parameter is Client usuarioSeleccionado)
            {
                // Copiamos los datos recibidos desde el SelectedItem de la interfaz a los parametros locales que tenemos en el ViewModel
                Id = Selected.Id;
                FullName = Selected.FullName;
                Address = Selected.Address;
                Saldo = Selected.Saldo;
            }
        }
        private void PerformLimpiarClientes(object? parameter = null)
        {
            Id = 0;
            FullName = string.Empty;
            Address = string.Empty;
            Saldo = 0;
        }
        #endregion
    }
}

//EXAMEN