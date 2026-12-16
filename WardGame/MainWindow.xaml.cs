using System;
using System.Windows;
using System.Windows.Controls;

namespace WardGame;
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        OsText.Text = Environment.OSVersion.VersionString;
    }

    private void ShowPage(string title, string subtitle, string detail)
    {
        PageTitle.Text = title;
        PageSubtitle.Text = subtitle;
        MessageBox.Show(detail, "WardGame", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Home_Click(object sender, RoutedEventArgs e)
    {
        PageTitle.Text = "Добро пожаловать в WardGame";
        PageSubtitle.Text = "Управляй игровым ПК в одном месте.";
    }
    private void Display_Click(object sender, RoutedEventArgs e) =>
        ShowPage("Экран и разрешение", "Разрешение, частота и масштабирование",
        "Следующий этап: получение доступных режимов монитора и безопасное применение разрешения с автоматическим возвратом при ошибке.");
    private void Boost_Click(object sender, RoutedEventArgs e) =>
        ShowPage("FPS Boost", "Проверяемая оптимизация Windows",
        "Следующий этап: анализ автозагрузки, игрового режима и фоновых процессов. Необратимые твики и сомнительные «FPS boost» отключены.");
    private void Colors_Click(object sender, RoutedEventArgs e) =>
        ShowPage("Цвета", "Яркость, гамма и насыщенность",
        "Следующий этап: поддерживаемые Windows и драйвером цветовые настройки и сохранение профилей.");
    private void Vpn_Click(object sender, RoutedEventArgs e) =>
        ShowPage("WardVPN", "Импорт внешних VPN-профилей",
        "VPN-подключение будет работать через установленный совместимый клиент/провайдер. Не вводи приватные ключи в публичные чаты и не импортируй неизвестные конфигурации.");
    private void Monitor_Click(object sender, RoutedEventArgs e) =>
        ShowPage("Мониторинг", "CPU, GPU, RAM, температура и FPS",
        "Следующий этап: подключение датчиков оборудования и оверлея. Доступность датчиков зависит от драйверов.");
    private void Games_Click(object sender, RoutedEventArgs e) =>
        ShowPage("Игры", "Библиотека и официальные магазины",
        "Каталог будет открывать официальные страницы покупки и запускать только обнаруженные установленные игры.");
    private void Settings_Click(object sender, RoutedEventArgs e) =>
        ShowPage("Настройки", "Параметры WardGame",
        "Здесь появятся тема, язык, запуск с Windows, резервное копирование и восстановление настроек.");
}
