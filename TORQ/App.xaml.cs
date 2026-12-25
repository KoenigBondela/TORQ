﻿using System.Windows;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TORQ.Data;

namespace TORQ;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DbInitializer.Initialize();

        var window = new MainWindow();
        MainWindow = window;
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        // Переносим данные из WAL-журнала в основной файл TORQ.db при выходе.
        try
        {
            using var db = new TorqDbContext();
            db.Database.ExecuteSqlRaw("PRAGMA wal_checkpoint(TRUNCATE);");
            SqliteConnection.ClearAllPools();
        }
        catch
        {
            // Игнорируем ошибки checkpoint при завершении работы.
        }

        base.OnExit(e);
    }
}

