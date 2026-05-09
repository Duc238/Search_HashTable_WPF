using Search_HashTable_WPF.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Search_HashTable_WPF.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        private Hashtable _students;
        private ObservableCollection<Student> _StudentList;
        public ObservableCollection<Student> StudentList { get=>_StudentList; set { _StudentList = value;OnPropertyChanged(); } }

        private string _SearchId;
        public string SearchId
        {
            get => _SearchId;
            set
            {
                _SearchId = value;
                OnPropertyChanged();
            }
        }

        private Student _foundStudent;
        public Student FoundStudent
        {
            get => _foundStudent;
            set
            {
                _foundStudent = value;
                OnPropertyChanged();
            }
        }

        public ICommand SearchCommand { get; set; }

        public MainViewModel()
        {
            StudentList = new ObservableCollection<Student>();

            _students = new Hashtable(StringComparer.OrdinalIgnoreCase);

            AddStudent(new Student
            {
                Id = "HS001",
                Name = "Nguyen Van A",
                Age = 18
            });

            AddStudent(new Student
            {
                Id = "HS002",
                Name = "Tran Thi B",
                Age = 19
            });

            AddStudent(new Student
            {
                Id = "HS003",
                Name = "Le Van C",
                Age = 20
            });

            SearchCommand = new RelayCommand<object>(
                (p) => true,
                (p) => SearchStudent()
            );
        }

        private void AddStudent(Student student)
        {
            _students.Add(student.Id, student);
            StudentList.Add(student);
        }

        private void SearchStudent()
        {
            if (_students.ContainsKey(SearchId))
            {
                FoundStudent = (Student)_students[SearchId];
            }
            else
            {
                FoundStudent = null;
            }
        }
    }
}
