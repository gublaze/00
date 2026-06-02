using System;
using Avalonia.Controls;
using Npgsql;
using Dapper;

namespace ass.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        EditButton.Click += (s, e) =>
        {
            var EditProductsWindow = new EditProductsWindow();
            EditProductsWindow.Show();
            Close();
        };
     
        
        LoadData();
    }

   private void LoadData()
    {
        string connString = "Host = localhost; port =5432; username=postgres; database=shoess; password=12345 ";

        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        string sql = @"
        select 
            p.article as Артикул ,
            pn.title as Товар,
            p.price as Цена,
            p.discount as Скидка,
            p.stock_quantity as Остаток,
            p.description as Описание
            from products p
            left join product_names pn on p.product_name_id = pn.id
            ";

        var products = conn.Query<Product>(sql);
        var grid = this.FindControl<DataGrid>("ProductsGrid");
        grid.ItemsSource = products;
    }
}