﻿using System.Windows;
using TORQ.ViewModels;

namespace TORQ;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}