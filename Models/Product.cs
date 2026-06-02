namespace ass;

public class Product
{
    public string Артикул { get; set; }
    public string Товар { get; set; }
    public decimal Цена { get; set; }
    public decimal Скидка { get; set; }  // В shoess поле discount - DECIMAL
    public int Остаток { get; set; }
    public string Описание { get; set; }
}