using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Dapper;
using Npgsql;

namespace ass;

public partial class EditProductsWindow : Window
{
    

    public EditProductsWindow()
    {
        InitializeComponent();
        LoadData();
    }
    private ObservableCollection<Product> _products = new();
    string connString = "Host=localhost;Port=5432;Username=postgres;Database=shoess;password=12345";

    


    private void LoadData()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        string sql = @"
            SELECT 
                p.article as Артикул,
                pn.title as Товар,
                p.price as Цена,
                p.discount as Скидка,
                p.stock_quantity as Остаток,
                p.description as Описание
            FROM products p
            LEFT JOIN product_names pn ON p.product_name_id = pn.id";

        var products = conn.Query<Product>(sql);
        
        
        var grid = this.FindControl<DataGrid>("ProductsGrid");
        grid.ItemsSource = _products;
        
        foreach (var product in products)
            _products.Add(product);
        
    }

    private void SaveChanges_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        
        foreach (var product in _products)
        {
            string updateSql = @"
                UPDATE products 
                SET price = @Price,
                    discount = @Discount,
                    stock_quantity = @StockQuantity,
                    description = @Description
                WHERE article = @Article";
            
            conn.Execute(updateSql, new
            {
                Price = product.Цена,
                Discount = product.Скидка,
                StockQuantity = product.Остаток,
                Description = product.Описание,
                Article = product.Артикул
            });
        }
    }
}

