using EcoWash.Models;
using EcoWash.Services;
using EcoWash.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Windows.Input;

// EXAMEN
namespace EcoWash.ViewModels
{
    public class PanelLavadorasViewModel: BaseViewModel
    {
        #region atributos
        private Lavadora _lavadora = new Lavadora();
        private Tienda _selectedTienda;


        // Declaramos un objeto de tipo pelicula para manejar la seleccionada
        private Lavadora _lavadoraSeleccionada = new Lavadora();
        // Coleccion para almacenar las tiendas de la BBDD
        private List<Lavadora> _listaLavadoras;
        private ObservableCollection<Lavadora> _listaLavadorasVisibles;

        #endregion

        #region Propiedades
        public int Id
        {
            get { return _lavadora.Id; }
            set { _lavadora.Id = value; OnPropertyChanged(); }
        }
        public Tienda SelectedTienda
        {
            get => _selectedTienda;
            set
            {
                SetProperty(ref _selectedTienda, value);
                if (value != null) _lavadoraSeleccionada.TiendaId = value.Id;  // no estoy muy segura de esto
            }
        }
        public bool IsOccupied
        {
            get { return _lavadora.IsOccupied; }
            set { _lavadora.IsOccupied = value; OnPropertyChanged(); }
        }

        // lavadoras disponibles
        public ObservableCollection<Lavadora> ListaLavadorasVisibles
        {
            get => _listaLavadorasVisibles;
            set => SetProperty(ref _listaLavadorasVisibles, value);
        }
        public Lavadora LavadoraSelected
        {
            get { return _lavadoraSeleccionada; }
            set { _lavadoraSeleccionada = value; OnPropertyChanged(); }
        }
        #endregion
        #region Constructores

        // Delcaramos los comandos
        public ICommand CargarCommand { get; }


        //public ICommand SelectedItemChangedCommand { get; }


        public PanelLavadorasViewModel()
        {
            // Inicializamos los atributos
            _listaLavadoras = new();
            _listaLavadorasVisibles = new();

            // Inicializamos la lista de tiendas visibles
            ListaLavadorasVisibles = new ObservableCollection<Lavadora>();
            //SelectedItemChangedCommand = new RelayCommand(PerformSelectedItemChanged);

            // Inicializamos los comandos
            CargarCommand = new RelayCommand(PerformCargarLavadora);
        }

        #endregion
        #region Metodos
        private async void PerformCargarLavadora(object? parameter = null)
        {
            // Abrimos una conexion con la BBDD
            var service = new ServiceLavadora();

            // Cargamos las lavadoras desde la BBDD
            _listaLavadoras = await service.Listar();

            // Cargamos las tiendas en la ObservableCollection
            ListaLavadorasVisibles.Clear();
            foreach (var s in _listaLavadoras)
            {
                ListaLavadorasVisibles.Add(s);
            }
        }

        #endregion
    }
}

// EXAMEN
