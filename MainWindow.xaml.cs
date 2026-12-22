using prakt11.Models;
using System.Windows;
using System.Windows.Controls;

namespace prakt11
{
    public partial class MainWindow : Window
    {
        EstimateService est = new EstimateService();
        ICostItem target;

        public MainWindow()
        {
            InitializeComponent();
            txtPercent.TextChanged += MarkupChanged;
            target = est.Root;
            UpdateTree();
        }

        void UpdateTree()
        {
            tvEstimate.Items.Clear();
            TreeViewItem rootNode = MakeNode(est.Root);
            tvEstimate.Items.Add(rootNode);
            SelectNode(rootNode, target);
            UpdateTotal();
        }

        bool SelectNode(TreeViewItem node, ICostItem item)
        {
            if (node.Tag == item)
            {
                node.IsSelected = true;
                return true;
            }

            foreach (TreeViewItem child in node.Items)
            {
                if (SelectNode(child, item))
                    return true;
            }
            return false;
        }

        TreeViewItem MakeNode(ICostItem item)
        {
            TreeViewItem node = new TreeViewItem();
            node.Header = item.Name + " = " + item.Total;
            node.Tag = item;
            node.IsExpanded = true;

            CostGroup group = item as CostGroup;
            if (group != null)
            {
                foreach (ICostItem child in group.Items)
                    node.Items.Add(MakeNode(child));
            }
            return node;
        }

        ICostItem SelectedItem()
        {
            foreach (TreeViewItem node in tvEstimate.Items)
            {
                TreeViewItem found = FindSelected(node);
                if (found != null)
                    return found.Tag as ICostItem;
            }
            return null;
        }

        TreeViewItem FindSelected(TreeViewItem node)
        {
            if (node.IsSelected)
                return node;

            foreach (TreeViewItem child in node.Items)
            {
                TreeViewItem found = FindSelected(child);
                if (found != null)
                    return found;
            }
            return null;
        }

        void UpdateTotal()
        {
            if (txtStatus == null)
                return;

            ICostItem item = SelectedItem();
            if (item == null)
                item = est.Root;

            bool markup = chkMarkup.IsChecked == true;
            int percent = 0;
            if (markup)
            {
                if (!int.TryParse(txtPercent.Text, out percent))
                {
                    txtStatus.Text = "Неверный процент надбавки";
                    return;
                }
            }

            int total = (int)est.GetTotal(item, markup, percent);
            txtTotal.Text = "Итого: " + total;
        }

        void AddGroup(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название группы");
                return;
            }

            est.AddGroup(SelectedGroup(), txtName.Text);
            UpdateTree();
            txtStatus.Text = "Группа добавлена";
        }

        void AddItem(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название позиции");
                return;
            }

            int quantity;
            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество должно быть целым положительным числом");
                return;
            }

            int price;
            if (!int.TryParse(txtPrice.Text, out price) || price < 0)
            {
                MessageBox.Show("Цена должна быть неотрицательным числом");
                return;
            }

            est.AddItem(SelectedGroup(), txtName.Text, quantity, price);
            UpdateTree();
            txtStatus.Text = "Позиция добавлена";
        }

        CostGroup SelectedGroup()
        {
            CostGroup group = target as CostGroup;
            if (group == null)
                group = est.Root;
            return group;
        }

        void SelectionChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            ICostItem item = SelectedItem();
            if (item != null)
                target = item;
            UpdateTotal();
        }

        void MarkupChanged(object sender, RoutedEventArgs e)
        {
            UpdateTotal();
        }
    }
}
