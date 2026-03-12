using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
using Newtonsoft.Json;
using SubjectTracker.Models;

namespace SubjectTracker
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Subject> Subjects { get; set; } = new ObservableCollection<Subject>();
        private string dataFilePath = "data.json";

        public MainWindow()
        {
            InitializeComponent();

            Subjects.Add(new Subject { Name = "Прога", IsPassed = false });
            Subjects.Add(new Subject { Name = "Матан", IsPassed = true });
            Subjects.Add(new Subject { Name = "История", IsPassed = false });
            Subjects.Add(new Subject { Name = "Физ-ра", IsPassed = true });
            Subjects.Add(new Subject { Name = "Физика", IsPassed = false });
            Subjects.Add(new Subject { Name = "Алгебра", IsPassed = false });
            Subjects.Add(new Subject { Name = "Айиш", IsPassed = true });

            SubjectsListBox.ItemsSource = Subjects;
            LoadFromFile();
            UpdateStatus($"Загружено: {Subjects.Count} дисциплин");
        }

        private void FilterRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (FilterAll.IsChecked == true)
                SubjectsListBox.ItemsSource = Subjects;
            else if (FilterPassed.IsChecked == true)
                SubjectsListBox.ItemsSource = new ObservableCollection<Subject>(Subjects.Where(s => s.IsPassed));
            else if (FilterNotPassed.IsChecked == true)
                SubjectsListBox.ItemsSource = new ObservableCollection<Subject>(Subjects.Where(s => !s.IsPassed));

            UpdateStatus("Фильтр применён");
        }

        private void AddSubject_Click(object sender, RoutedEventArgs e)
        {
            string name = NewSubjectName.Text.Trim();
            if (string.IsNullOrEmpty(name) || name == "Название дисциплины")
            {
                MessageBox.Show("Введите название дисциплины!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isPassed = NewSubjectStatus.SelectedIndex == 1;
            Subjects.Add(new Subject { Name = name, IsPassed = isPassed });
            NewSubjectName.Text = "Название дисциплины";
            NewSubjectStatus.SelectedIndex = 0;
            UpdateStatus($"Добавлено: {name}");
        }

        private void DeleteSubject_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectsListBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите дисциплину!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var subject = SubjectsListBox.SelectedItem as Subject;
            Subjects.Remove(subject);
            UpdateStatus($"Удалено: {subject.Name}");
        }

        private void ToggleStatus_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectsListBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите дисциплину!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var subject = SubjectsListBox.SelectedItem as Subject;
            subject.IsPassed = !subject.IsPassed;
            UpdateStatus($"{subject.Name}: {(subject.IsPassed ? "Сдано" : "Не сдано")}");
        }

        private void SaveToFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string json = JsonConvert.SerializeObject(Subjects, Formatting.Indented);
                File.WriteAllText(dataFilePath, json);
                UpdateStatus($"Сохранено: {Path.GetFullPath(dataFilePath)}");
                MessageBox.Show("Данные сохранены!", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadFromFile_Click(object sender, RoutedEventArgs e) => LoadFromFile();

        private void LoadFromFile()
        {
            try
            {
                if (File.Exists(dataFilePath))
                {
                    string json = File.ReadAllText(dataFilePath);
                    var loadedSubjects = JsonConvert.DeserializeObject<ObservableCollection<Subject>>(json);
                    Subjects.Clear();
                    foreach (var subject in loadedSubjects)
                        Subjects.Add(subject);
                    UpdateStatus($"Загружено из {dataFilePath}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SubjectsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SubjectsListBox.SelectedItem != null)
                UpdateStatus($"Выбрано: {(SubjectsListBox.SelectedItem as Subject).Name}");
        }

        private void UpdateStatus(string message)
        {
            
            if (Subjects == null)
            {
                if (StatusText != null)
                    StatusText.Text = message;
                return;
            }

            int total = Subjects.Count;
            int passed = Subjects.Count(s => s.IsPassed);

          
            if (StatusText != null)
            {
                StatusText.Text = $"{message} | Всего: {total} | Сдано: {passed} | Не сдано: {total - passed}";
            }
        }

        private void NewSubjectStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}