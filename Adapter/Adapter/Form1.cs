using AdapterDLL;
using System;
using System.Windows.Forms;

namespace Adapter
{
    public partial class Form1 : Form
    {
        private Random rand = new Random();
        private DynamicNumberArray _currentArray = new DynamicNumberArray();
        private NumberSet _currentSet = new NumberSet();
        private NumberCollectionAdapter _adapter = new NumberCollectionAdapter();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerateArray_Click(object sender, EventArgs e)
        {
            _currentArray = new DynamicNumberArray();
            int count = rand.Next(6, 12);

            for (int i = 0; i < count; i++)
            {
                _currentArray.Add(rand.Next(1, 15));
            }

            _currentSet = _adapter.ToNumberSet(_currentArray);

            RefreshListBoxes();
            RefreshRichTextBox("Generated Dynamic Array -> Adapted to Number Set");
        }

        private void btnGenerateSet_Click(object sender, EventArgs e)
        {
            _currentSet = new NumberSet();
            int targetCount = rand.Next(5, 10);

            while (_currentSet.Count < targetCount)
            {
                _currentSet.Add(rand.Next(1, 20));
            }

            _currentArray = _adapter.ToDynamicArray(_currentSet);

            RefreshListBoxes();
            RefreshRichTextBox("Generated Number Set -> Adapted to Dynamic Array");
        }

        void RefreshRichTextBox(string actionHeader = "")
        {
            rtbOutput.Clear();

            if (!string.IsNullOrEmpty(actionHeader))
            {
                rtbOutput.AppendText($"=== {actionHeader} ==={Environment.NewLine}");
            }

            rtbOutput.AppendText($"Dynamic Array ({_currentArray.Count} items): {_currentArray}{Environment.NewLine}");
            rtbOutput.AppendText($"Number Set ({_currentSet.Count} unique): {_currentSet}");
        }

        void RefreshListBoxes()
        {
            lbArray.Items.Clear();
            for (int i = 0; i < _currentArray.Count; i++)
            {
                lbArray.Items.Add(_currentArray.Get(i));
            }

            lbSet.Items.Clear();
            foreach (int num in _currentSet.ToRawArray())
            {
                lbSet.Items.Add(num);
            }
        }
    }
}