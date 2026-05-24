using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MeuApp.Models;
using MeuApp.Services;

namespace MeuApp.Views
{
    public partial class HomeWindow : Window
    {
        private readonly User _loggedUser;
        private readonly OrderService _orderService;
        private readonly InventoryService _inventoryService;
        private readonly AppointmentService _appointmentService;

        private readonly List<string> _orderStatuses = new List<string>
        {
            "Pedidos pendentes",
            "Preparando para envio",
            "Enviados",
            "Entregues",
            "Devoluções à receber",
            "Devoluções recebidas",
            "Troca reenviadas"
        };

        private readonly List<string> _appointmentStatuses = new List<string>
        {
            "Agendado",
            "Confirmado",
            "Em atendimento",
            "Finalizado",
            "Cancelado"
        };

        private string _selectedOrderStatus = "Pedidos pendentes";
        private string _searchText = "";
        private DateTime _selectedAppointmentDate = DateTime.Today;

        public HomeWindow(User loggedUser)
        {
            InitializeComponent();

            _loggedUser = loggedUser;
            _orderService = new OrderService();
            _inventoryService = new InventoryService();
            _appointmentService = new AppointmentService();

            LoggedUserTextBlock.Text = $"Logado como: {_loggedUser.Name}";

            LoadOrdersPanel();
        }

        private void OrdersMenuButton_Click(object sender, RoutedEventArgs e)
        {
            LoadOrdersPanel();
        }

        private void InventoryMenuButton_Click(object sender, RoutedEventArgs e)
        {
            LoadInventoryPanel();
        }

        private void AppointmentsMenuButton_Click(object sender, RoutedEventArgs e)
        {
            LoadAppointmentsPanel();
        }

        private void LoadOrdersPanel()
        {
            SetActiveMenuButton(OrdersMenuButton);

            PageTitleTextBlock.Text = "Pedidos";
            PageSubtitleTextBlock.Text = "Gerencie os pedidos da loja por etapa.";

            TopControlsPanel.Children.Clear();
            ContentPanel.Children.Clear();

            TextBox searchBox = new TextBox
            {
                Height = 42,
                FontSize = 15,
                Padding = new Thickness(12, 0, 12, 0),
                VerticalContentAlignment = VerticalAlignment.Center,
                Text = _searchText,
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush(ToColor("#D1D5DB")),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 0, 14)
            };

            searchBox.TextChanged += (sender, e) =>
            {
                _searchText = searchBox.Text;
                RenderOrders();
            };

            TopControlsPanel.Children.Add(searchBox);

            WrapPanel statusTabs = new WrapPanel
            {
                Orientation = Orientation.Horizontal
            };

            foreach (string status in _orderStatuses)
            {
                Button statusButton = new Button
                {
                    Content = status,
                    Height = 36,
                    Padding = new Thickness(14, 0, 14, 0),
                    Margin = new Thickness(0, 0, 8, 8),
                    BorderThickness = new Thickness(0),
                    Cursor = System.Windows.Input.Cursors.Hand,
                    FontWeight = FontWeights.Bold,
                    Background = status == _selectedOrderStatus
                        ? new SolidColorBrush(ToColor("#2563EB"))
                        : Brushes.White,
                    Foreground = status == _selectedOrderStatus
                        ? Brushes.White
                        : new SolidColorBrush(ToColor("#374151"))
                };

                statusButton.Click += (sender, e) =>
                {
                    _selectedOrderStatus = status;
                    LoadOrdersPanel();
                };

                statusTabs.Children.Add(statusButton);
            }

            TopControlsPanel.Children.Add(statusTabs);

            RenderOrders();
        }

        private void RenderOrders()
        {
            ContentPanel.Children.Clear();

            List<Order> orders = _orderService.GetOrders()
                .Where(order => order.Status == _selectedOrderStatus)
                .Where(order =>
                    string.IsNullOrWhiteSpace(_searchText)
                    || order.Items.Any(item => item.ProductName.Contains(_searchText, StringComparison.OrdinalIgnoreCase))
                    || order.CustomerName.Contains(_searchText, StringComparison.OrdinalIgnoreCase)
                    || order.ShippingAddress.Contains(_searchText, StringComparison.OrdinalIgnoreCase)
                    || order.Id.ToString().Contains(_searchText))
                .ToList();

            WrapPanel cardsPanel = new WrapPanel
            {
                Orientation = Orientation.Horizontal
            };

            if (orders.Count == 0)
            {
                ContentPanel.Children.Add(CreateEmptyMessage("Nenhum pedido encontrado nessa etapa."));
                return;
            }

            foreach (Order order in orders)
            {
                Border card = CreateBaseCard(285, 315);

                StackPanel content = new StackPanel();

                content.Children.Add(CreateSmallText($"Pedido #{order.Id}", "#2563EB", 13, FontWeights.Bold));
                content.Children.Add(CreateTitleText("Produtos do pedido"));

                foreach (OrderItem item in order.Items)
                {
                    content.Children.Add(CreateInfoText($"{item.Quantity}x {item.ProductName} - R$ {item.TotalPrice:F2}"));
                }
                content.Children.Add(CreateInfoText($"Cliente: {order.CustomerName}"));
                content.Children.Add(CreateInfoText($"Telefone: {order.CustomerPhone}"));
                content.Children.Add(CreateInfoText($"Endereço: {order.ShippingAddress}"));
                content.Children.Add(CreateInfoText($"Data do pedido: {order.OrderDate}"));
                content.Children.Add(CreateInfoText($"Prazo: {order.Deadline}"));
                content.Children.Add(CreateInfoText($"Total: R$ {order.TotalPrice:F2}"));

                TextBlock statusText = new TextBlock
                {
                    Text = $"Status atual: {order.Status}",
                    FontSize = 13,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(ToColor("#374151")),
                    Margin = new Thickness(0, 8, 0, 6)
                };

                content.Children.Add(statusText);

                ComboBox statusComboBox = new ComboBox
                {
                    ItemsSource = _orderStatuses,
                    SelectedItem = order.Status,
                    Height = 36,
                    Margin = new Thickness(0, 4, 0, 0),
                    Background = Brushes.White
                };

                statusComboBox.SelectionChanged += (sender, e) =>
                {
                    if (statusComboBox.SelectedItem == null)
                    {
                        return;
                    }

                    string newStatus = statusComboBox.SelectedItem.ToString() ?? order.Status;

                    if (newStatus == order.Status)
                    {
                        return;
                    }

                    MessageBoxResult result = MessageBox.Show(
                        $"Mover o pedido #{order.Id} para '{newStatus}'?",
                        "Confirmar alteração de status",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question
                    );

                    if (result == MessageBoxResult.Yes)
                    {
                        bool updated = _orderService.UpdateOrderStatus(order.Id, newStatus, out string message);

                        MessageBox.Show(
                            message,
                            updated ? "Sucesso" : "Aviso",
                            MessageBoxButton.OK,
                            updated ? MessageBoxImage.Information : MessageBoxImage.Warning
                        );

                        LoadOrdersPanel();
                    }
                    else
                    {
                        statusComboBox.SelectedItem = order.Status;
                    }
                };

                content.Children.Add(statusComboBox);

                card.Child = content;
                cardsPanel.Children.Add(card);
            }

            ContentPanel.Children.Add(cardsPanel);
        }

        private void LoadInventoryPanel()
        {
            SetActiveMenuButton(InventoryMenuButton);

            PageTitleTextBlock.Text = "Estoque";
            PageSubtitleTextBlock.Text = "Controle os produtos disponíveis na loja.";

            TopControlsPanel.Children.Clear();
            ContentPanel.Children.Clear();

            List<InventoryItem> items = _inventoryService.GetItems();

            WrapPanel cardsPanel = new WrapPanel
            {
                Orientation = Orientation.Horizontal
            };

            foreach (InventoryItem item in items)
            {
                Border card = CreateBaseCard(260, 235);

                StackPanel content = new StackPanel();

                content.Children.Add(CreateSmallText($"Produto #{item.Id}", "#2563EB", 13, FontWeights.Bold));
                content.Children.Add(CreateTitleText(item.ProductName));
                content.Children.Add(CreateInfoText($"Categoria: {item.Category}"));
                content.Children.Add(CreateInfoText($"Preço: R$ {item.Price:F2}"));

                TextBlock stockText = new TextBlock
                {
                    Text = $"Estoque: {item.StockQuantity}",
                    FontSize = 24,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(ToColor("#111827")),
                    Margin = new Thickness(0, 10, 0, 16)
                };

                content.Children.Add(stockText);

                StackPanel buttonsPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal
                };

                Button removeButton = new Button
                {
                    Content = "- Retirar",
                    Width = 100,
                    Height = 36,
                    Background = new SolidColorBrush(ToColor("#991B1B")),
                    Foreground = Brushes.White,
                    BorderThickness = new Thickness(0),
                    Cursor = System.Windows.Input.Cursors.Hand,
                    Margin = new Thickness(0, 0, 10, 0)
                };

                removeButton.Click += (sender, e) =>
                {
                    MessageBoxResult result = MessageBox.Show(
                        $"Deseja retirar 1 unidade de '{item.ProductName}'?",
                        "Confirmar retirada",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question
                    );

                    if (result == MessageBoxResult.Yes)
                    {
                        bool removed = _inventoryService.RemoveStock(item.Id);

                        if (!removed)
                        {
                            MessageBox.Show(
                                "Não foi possível retirar. Produto sem estoque.",
                                "Estoque insuficiente",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning
                            );
                        }

                        LoadInventoryPanel();
                    }
                };

                Button addButton = new Button
                {
                    Content = "+ Adicionar",
                    Width = 110,
                    Height = 36,
                    Background = new SolidColorBrush(ToColor("#047857")),
                    Foreground = Brushes.White,
                    BorderThickness = new Thickness(0),
                    Cursor = System.Windows.Input.Cursors.Hand
                };

                addButton.Click += (sender, e) =>
                {
                    MessageBoxResult result = MessageBox.Show(
                        $"Deseja adicionar 1 unidade de '{item.ProductName}'?",
                        "Confirmar adição",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question
                    );

                    if (result == MessageBoxResult.Yes)
                    {
                        _inventoryService.AddStock(item.Id);
                        LoadInventoryPanel();
                    }
                };

                buttonsPanel.Children.Add(removeButton);
                buttonsPanel.Children.Add(addButton);

                content.Children.Add(buttonsPanel);

                card.Child = content;
                cardsPanel.Children.Add(card);
            }

            ContentPanel.Children.Add(cardsPanel);
        }

        private void LoadAppointmentsPanel()
        {
            SetActiveMenuButton(AppointmentsMenuButton);

            PageTitleTextBlock.Text = "Agendamentos";
            PageSubtitleTextBlock.Text = "Veja e cadastre serviços por dia e horário.";

            TopControlsPanel.Children.Clear();
            ContentPanel.Children.Clear();

            StackPanel topPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal
            };

            TextBlock label = new TextBlock
            {
                Text = "Escolha o dia:",
                FontSize = 15,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(ToColor("#374151")),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 12, 0)
            };

            DatePicker datePicker = new DatePicker
            {
                SelectedDate = _selectedAppointmentDate,
                Width = 180,
                Height = 36,
                Margin = new Thickness(0, 0, 16, 0)
            };

            datePicker.SelectedDateChanged += (sender, e) =>
            {
                _selectedAppointmentDate = datePicker.SelectedDate ?? DateTime.Today;
                RenderAppointments(_selectedAppointmentDate);
            };

            Button newAppointmentButton = new Button
            {
                Content = "+ Novo Agendamento",
                Height = 36,
                Padding = new Thickness(16, 0, 16, 0),
                Background = new SolidColorBrush(ToColor("#2563EB")),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                FontWeight = FontWeights.Bold,
                Cursor = System.Windows.Input.Cursors.Hand
            };

            newAppointmentButton.Click += (sender, e) =>
            {
                OpenNewAppointmentWindow();
            };

            topPanel.Children.Add(label);
            topPanel.Children.Add(datePicker);
            topPanel.Children.Add(newAppointmentButton);

            TopControlsPanel.Children.Add(topPanel);

            RenderAppointments(_selectedAppointmentDate);
        }

        private void RenderAppointments(DateTime selectedDate)
        {
            ContentPanel.Children.Clear();

            List<Appointment> appointments = _appointmentService.GetAppointmentsByDate(selectedDate);

            TimeSpan start = new TimeSpan(8, 0, 0);
            TimeSpan end = new TimeSpan(17, 0, 0);

            for (TimeSpan current = start; current <= end; current = current.Add(TimeSpan.FromMinutes(30)))
            {
                string timeText = current.ToString(@"hh\:mm");

                List<Appointment> appointmentsAtTime = appointments
                    .Where(item => item.Time == timeText)
                    .ToList();

                Expander timeExpander = new Expander
                {
                    Header = $"{timeText} - {appointmentsAtTime.Count} agendamento(s)",
                    FontSize = 17,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(ToColor("#111827")),
                    Background = Brushes.White,
                    Margin = new Thickness(0, 0, 0, 12),
                    Padding = new Thickness(14),
                    IsExpanded = appointmentsAtTime.Count > 0
                };

                StackPanel appointmentsPanel = new StackPanel
                {
                    Margin = new Thickness(0, 12, 0, 0)
                };

                if (appointmentsAtTime.Count == 0)
                {
                    appointmentsPanel.Children.Add(new TextBlock
                    {
                        Text = "Horário livre",
                        FontSize = 15,
                        Foreground = new SolidColorBrush(ToColor("#6B7280")),
                        Margin = new Thickness(0, 0, 0, 8)
                    });
                }
                else
                {
                    foreach (Appointment appointment in appointmentsAtTime)
                    {
                        appointmentsPanel.Children.Add(CreateAppointmentCard(appointment));
                    }
                }

                timeExpander.Content = appointmentsPanel;
                ContentPanel.Children.Add(timeExpander);
            }
        }

        private void OpenNewAppointmentWindow()
        {
            Window window = new Window
            {
                Title = "Novo Agendamento",
                Width = 450,
                Height = 650,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = new SolidColorBrush(ToColor("#F3F4F6"))
            };

            Grid mainGrid = new Grid();

            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            ScrollViewer scrollViewer = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            };

            StackPanel panel = new StackPanel
            {
                Margin = new Thickness(24)
            };

            TextBox customerNameTextBox = CreateFormTextBox();
            TextBox customerPhoneTextBox = CreateFormTextBox();
            TextBox petNameTextBox = CreateFormTextBox();
            TextBox petTypeTextBox = CreateFormTextBox();
            TextBox serviceTypeTextBox = CreateFormTextBox();

            DatePicker datePicker = new DatePicker
            {
                SelectedDate = _selectedAppointmentDate,
                Height = 36,
                Margin = new Thickness(0, 0, 0, 12)
            };

            ComboBox timeComboBox = new ComboBox
            {
                Height = 36,
                Margin = new Thickness(0, 0, 0, 12)
            };

            TimeSpan start = new TimeSpan(8, 0, 0);
            TimeSpan end = new TimeSpan(17, 0, 0);

            for (TimeSpan current = start; current <= end; current = current.Add(TimeSpan.FromMinutes(30)))
            {
                timeComboBox.Items.Add(current.ToString(@"hh\:mm"));
            }

            timeComboBox.SelectedItem = "08:00";

            ComboBox statusComboBox = new ComboBox
            {
                Height = 36,
                Margin = new Thickness(0, 0, 0, 18),
                ItemsSource = _appointmentStatuses,
                SelectedItem = "Agendado"
            };

            panel.Children.Add(CreateFormLabel("Nome do tutor"));
            panel.Children.Add(customerNameTextBox);

            panel.Children.Add(CreateFormLabel("Telefone"));
            panel.Children.Add(customerPhoneTextBox);

            panel.Children.Add(CreateFormLabel("Nome do pet"));
            panel.Children.Add(petNameTextBox);

            panel.Children.Add(CreateFormLabel("Tipo do pet"));
            panel.Children.Add(petTypeTextBox);

            panel.Children.Add(CreateFormLabel("Serviço"));
            panel.Children.Add(serviceTypeTextBox);

            panel.Children.Add(CreateFormLabel("Data"));
            panel.Children.Add(datePicker);

            panel.Children.Add(CreateFormLabel("Horário"));
            panel.Children.Add(timeComboBox);

            panel.Children.Add(CreateFormLabel("Status"));
            panel.Children.Add(statusComboBox);

            scrollViewer.Content = panel;

            Border footer = new Border
            {
                Background = Brushes.White,
                Padding = new Thickness(24, 14, 24, 14),
                BorderBrush = new SolidColorBrush(ToColor("#E5E7EB")),
                BorderThickness = new Thickness(0, 1, 0, 0)
            };

            StackPanel footerPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            Button cancelButton = new Button
            {
                Content = "Cancelar",
                Width = 110,
                Height = 40,
                Background = new SolidColorBrush(ToColor("#6B7280")),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                FontWeight = FontWeights.Bold,
                Cursor = System.Windows.Input.Cursors.Hand,
                Margin = new Thickness(0, 0, 10, 0)
            };

            cancelButton.Click += (sender, e) =>
            {
                window.Close();
            };

            Button saveButton = new Button
            {
                Content = "Confirmar Agendamento",
                Width = 190,
                Height = 40,
                Background = new SolidColorBrush(ToColor("#2563EB")),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                FontWeight = FontWeights.Bold,
                Cursor = System.Windows.Input.Cursors.Hand
            };

            saveButton.Click += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(customerNameTextBox.Text) ||
                    string.IsNullOrWhiteSpace(petNameTextBox.Text) ||
                    string.IsNullOrWhiteSpace(serviceTypeTextBox.Text) ||
                    datePicker.SelectedDate == null ||
                    timeComboBox.SelectedItem == null)
                {
                    MessageBox.Show(
                        "Preencha pelo menos tutor, pet, serviço, data e horário.",
                        "Campos obrigatórios",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );

                    return;
                }

                Appointment newAppointment = new Appointment
                {
                    CustomerName = customerNameTextBox.Text.Trim(),
                    CustomerPhone = customerPhoneTextBox.Text.Trim(),
                    PetName = petNameTextBox.Text.Trim(),
                    PetType = petTypeTextBox.Text.Trim(),
                    ServiceType = serviceTypeTextBox.Text.Trim(),
                    Date = datePicker.SelectedDate.Value.ToString("yyyy-MM-dd"),
                    Time = timeComboBox.SelectedItem.ToString() ?? "08:00",
                    Status = statusComboBox.SelectedItem?.ToString() ?? "Agendado"
                };

                _appointmentService.AddAppointment(newAppointment);

                _selectedAppointmentDate = datePicker.SelectedDate.Value;

                MessageBox.Show(
                    "Agendamento criado com sucesso.",
                    "Agendado",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );

                window.Close();

                LoadAppointmentsPanel();
            };

            footerPanel.Children.Add(cancelButton);
            footerPanel.Children.Add(saveButton);

            footer.Child = footerPanel;

            Grid.SetRow(scrollViewer, 0);
            Grid.SetRow(footer, 1);

            mainGrid.Children.Add(scrollViewer);
            mainGrid.Children.Add(footer);

            window.Content = mainGrid;
            window.ShowDialog();
        }

        private Border CreateAppointmentCard(Appointment appointment)
        {
            Border card = new Border
            {
                Background = new SolidColorBrush(ToColor("#F9FAFB")),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(16),
                Margin = new Thickness(0, 0, 0, 10)
            };

            Grid grid = new Grid();

            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(220) });

            StackPanel infoPanel = new StackPanel();

            infoPanel.Children.Add(new TextBlock
            {
                Text = $"{appointment.ServiceType} - {appointment.PetName}",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(ToColor("#111827")),
                Margin = new Thickness(0, 0, 0, 6)
            });

            infoPanel.Children.Add(CreateInfoText($"Tutor: {appointment.CustomerName}"));
            infoPanel.Children.Add(CreateInfoText($"Telefone: {appointment.CustomerPhone}"));
            infoPanel.Children.Add(CreateInfoText($"Pet: {appointment.PetType}"));
            infoPanel.Children.Add(CreateInfoText($"Status atual: {appointment.Status}"));

            Grid.SetColumn(infoPanel, 0);
            grid.Children.Add(infoPanel);

            StackPanel actionPanel = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center
            };

            TextBlock statusLabel = new TextBlock
            {
                Text = "Trocar status:",
                FontSize = 13,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(ToColor("#374151")),
                Margin = new Thickness(0, 0, 0, 6)
            };

            ComboBox statusComboBox = new ComboBox
            {
                ItemsSource = _appointmentStatuses,
                SelectedItem = appointment.Status,
                Height = 34,
                Margin = new Thickness(0, 0, 0, 8)
            };

            Button updateButton = new Button
            {
                Content = "Salvar status",
                Height = 34,
                Background = new SolidColorBrush(ToColor("#2563EB")),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                FontWeight = FontWeights.Bold,
                Cursor = System.Windows.Input.Cursors.Hand
            };

            updateButton.Click += (sender, e) =>
            {
                if (statusComboBox.SelectedItem == null)
                {
                    return;
                }

                string newStatus = statusComboBox.SelectedItem.ToString() ?? appointment.Status;

                MessageBoxResult result = MessageBox.Show(
                    $"Alterar status do agendamento #{appointment.Id} para '{newStatus}'?",
                    "Confirmar status",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.Yes)
                {
                    _appointmentService.UpdateAppointmentStatus(appointment.Id, newStatus);
                    RenderAppointments(_selectedAppointmentDate);
                }
            };

            actionPanel.Children.Add(statusLabel);
            actionPanel.Children.Add(statusComboBox);
            actionPanel.Children.Add(updateButton);

            Grid.SetColumn(actionPanel, 1);
            grid.Children.Add(actionPanel);

            card.Child = grid;

            return card;
        }

        private Border CreateBaseCard(double width, double minHeight)
        {
            return new Border
            {
                Width = width,
                MinHeight = minHeight,
                Background = Brushes.White,
                CornerRadius = new CornerRadius(16),
                Padding = new Thickness(20),
                Margin = new Thickness(0, 0, 18, 18)
            };
        }

        private TextBlock CreateTitleText(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(ToColor("#111827")),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 8, 0, 12)
            };
        }

        private TextBlock CreateInfoText(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 14,
                Foreground = new SolidColorBrush(ToColor("#4B5563")),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 7)
            };
        }

        private TextBlock CreateSmallText(string text, string color, double fontSize, FontWeight fontWeight)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = fontSize,
                FontWeight = fontWeight,
                Foreground = new SolidColorBrush(ToColor(color)),
                Margin = new Thickness(0, 0, 0, 4)
            };
        }

        private TextBlock CreateEmptyMessage(string message)
        {
            return new TextBlock
            {
                Text = message,
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(ToColor("#6B7280")),
                Margin = new Thickness(0, 30, 0, 0)
            };
        }

        private TextBlock CreateFormLabel(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 13,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(ToColor("#374151")),
                Margin = new Thickness(0, 0, 0, 5)
            };
        }

        private TextBox CreateFormTextBox()
        {
            return new TextBox
            {
                Height = 36,
                FontSize = 14,
                Padding = new Thickness(10, 0, 10, 0),
                VerticalContentAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 12),
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush(ToColor("#D1D5DB")),
                BorderThickness = new Thickness(1)
            };
        }

        private void SetActiveMenuButton(Button activeButton)
        {
            Button[] buttons =
            {
                OrdersMenuButton,
                InventoryMenuButton,
                AppointmentsMenuButton
            };

            foreach (Button button in buttons)
            {
                button.Background = new SolidColorBrush(ToColor("#1F2937"));
                button.Foreground = new SolidColorBrush(ToColor("#D1D5DB"));
            }

            activeButton.Background = new SolidColorBrush(ToColor("#2563EB"));
            activeButton.Foreground = Brushes.White;
        }

        private Color ToColor(string hex)
        {
            return (Color)ColorConverter.ConvertFromString(hex);
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();

            Close();
        }
    }
}