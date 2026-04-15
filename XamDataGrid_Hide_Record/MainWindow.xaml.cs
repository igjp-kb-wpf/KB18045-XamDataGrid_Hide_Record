using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace XamDataGrid_Hide_Record
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            this.DataContext = new ViewModel();
        }
    }

    public class ViewModel : INotifyPropertyChanged
    {
        public ViewModel()
        {
            m_gridData = new ObservableCollection<TestData>();

            for (var i = 0; i < 100; i++)
            {
                m_gridData.Add(new TestData { Id = i, Test1 = i % 10, Test2 = "Test" + i, IsVisible = i % 2 == 0 ? true : false });
            }
        }


        private ObservableCollection<TestData> m_gridData;
        public ObservableCollection<TestData> GridData
        {
            get { return m_gridData; }
            set
            {
                m_gridData = value;
                NotifyPropertyChanged("GridData");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void NotifyPropertyChanged(String info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
        }
    }

    public class TestData : INotifyPropertyChanged
    {
        private int m_id;
        public int Id
        {
            get { return m_id; }
            set
            {
                m_id = value;
                NotifyPropertyChanged("Id");
            }
        }

        private double m_test1;
        public double Test1
        {
            get { return m_test1; }
            set
            {
                m_test1 = value;
                NotifyPropertyChanged("Test1");
            }
        }

        private String? m_test2;
        public String? Test2
        {
            get { return m_test2; }
            set
            {
                m_test2 = value;
                NotifyPropertyChanged("Test2");
            }
        }

        private bool m_isVisible;
        public bool IsVisible
        {
            get { return m_isVisible; }
            set
            {
                m_isVisible = value;
                NotifyPropertyChanged("IsVisible");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void NotifyPropertyChanged(String info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
        }
    }
}