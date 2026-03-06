namespace Lab7._2_OOAP
{
    public enum TaskType {Editing, Layout, Design, Printing}

    public partial class Form1 : Form
    {
        private Editor _editor;
        private LayoutArtist _layoutArtist;
        private Designer _designer;

        public Form1()
        {
            InitializeComponent();
            InitializeChain();
            InitializeUI();
        }

        private void InitializeChain()
        {
            _editor = new Editor();
            _layoutArtist = new LayoutArtist();
            _designer = new Designer();
            _editor.SetNext(_layoutArtist);
            _layoutArtist.SetNext(_designer);
        }

        private void InitializeUI()
        {
            cmbTaskType.Items.Add(new ComboItem { Text = "Внесення правок", Value = TaskType.Editing });
            cmbTaskType.Items.Add(new ComboItem { Text = "Оформлення макету", Value = TaskType.Layout });
            cmbTaskType.Items.Add(new ComboItem { Text = "Створення дизайну", Value = TaskType.Design });

            cmbTaskType.SelectedIndex = 0;
        }

        private void btnAssignTask_Click(object sender, EventArgs e)
        {
            string desc = txtTaskDescription.Text;
            if (string.IsNullOrWhiteSpace(desc))
            {
                MessageBox.Show("Введіть опис задачі!");
                return;
            }

            ComboItem selectedItem = (ComboItem)cmbTaskType.SelectedItem;
            MagazineTask newTask = new MagazineTask(desc, selectedItem.Value);

            logListBox.Items.Add("---------------------------------------------------");
            logListBox.Items.Add($"НОВА ЗАДАЧА: {desc} ({selectedItem.Text})");

            _editor.HandleTask(newTask, logListBox);

            logListBox.TopIndex = logListBox.Items.Count - 1;
            txtTaskDescription.Clear();
        }
    }

    public class ComboItem
    {
        public string Text { get; set; }
        public TaskType Value { get; set; }

        public override string ToString()
        {
            return Text;
        }
    }
}
