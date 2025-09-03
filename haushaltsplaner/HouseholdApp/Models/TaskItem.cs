using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;

namespace HouseholdApp.Models
{
    public partial class TaskItem : ObservableObject
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }

        [ObservableProperty]
        private bool _isCompleted;

        public string AssignedTo { get; set; }
        public string CreatedBy { get; set; }
        public int EstimatedDuration { get; set; }

        [ObservableProperty]
        private string _priority; // Neue Eigenschaft für die Wichtigkeit
        public bool IsReceived { get; set; } // Neues Feld
    }
}