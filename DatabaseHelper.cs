using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace AP_Final_Project
{
    public static class DatabaseHelper
    {
        private static string connectionString = "Data Source=game_data.db";

        public static void InitializeDatabase()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            // جدول اطلاعات بازیکن (سکه و امتیاز)
            var cmdPlayer = connection.CreateCommand();
            cmdPlayer.CommandText = @"
                CREATE TABLE IF NOT EXISTS PlayerData (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Coins INTEGER NOT NULL,
                    HighScore INTEGER NOT NULL
                );
                INSERT OR IGNORE INTO PlayerData (Id, Coins, HighScore) VALUES (1, 0, 0);
            ";
            cmdPlayer.ExecuteNonQuery();

            // جدول آیتم‌های فروشگاه
            var cmdShop = connection.CreateCommand();
            cmdShop.CommandText = @"
                CREATE TABLE IF NOT EXISTS ShopItems (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ItemName TEXT NOT NULL,
                    Price INTEGER NOT NULL,
                    IsPurchased INTEGER NOT NULL,
                    IsEquipped INTEGER NOT NULL
                );
            ";
            cmdShop.ExecuteNonQuery();

            // درج آیتم‌های پیش‌فرض اگر جدول خالی باشد
            var cmdInsert = connection.CreateCommand();
            cmdInsert.CommandText = @"
                INSERT OR IGNORE INTO ShopItems (Id, ItemName, Price, IsPurchased, IsEquipped)
                VALUES 
                    (1, 'Ship Skin - Red Eagle', 500, 0, 0),
                    (2, 'Bullet Style - Plasma', 300, 0, 0),
                    (3, 'Background - Galaxy', 400, 0, 0),
                    (4, 'Extra Life Booster', 1000, 0, 0);
            ";
            cmdInsert.ExecuteNonQuery();
        }

        // ---------- کوین و های اسکور ----------
        public static int GetCoins()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Coins FROM PlayerData WHERE Id = 1";
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static void AddCoins(int amount)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "UPDATE PlayerData SET Coins = Coins + @amount WHERE Id = 1";
            cmd.Parameters.AddWithValue("@amount", amount);
            cmd.ExecuteNonQuery();
        }

        public static void SpendCoins(int amount)
        {
            int current = GetCoins();
            if (current >= amount)
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "UPDATE PlayerData SET Coins = Coins - @amount WHERE Id = 1";
                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.ExecuteNonQuery();
            }
        }

        public static int GetHighScore()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT HighScore FROM PlayerData WHERE Id = 1";
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static void SetHighScore(int score)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "UPDATE PlayerData SET HighScore = @score WHERE Id = 1";
            cmd.Parameters.AddWithValue("@score", score);
            cmd.ExecuteNonQuery();
        }

        // ---------- آیتم‌های فروشگاه ----------
        public static List<ShopItem> GetShopItems()
        {
            var items = new List<ShopItem>();
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, ItemName, Price, IsPurchased, IsEquipped FROM ShopItems";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new ShopItem
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetInt32(2),
                    IsPurchased = reader.GetInt32(3) == 1,
                    IsEquipped = reader.GetInt32(4) == 1
                });
            }
            return items;
        }

        public static void PurchaseItem(int itemId)
        {
            var item = GetShopItems().Find(i => i.Id == itemId);
            if (item != null && !item.IsPurchased && GetCoins() >= item.Price)
            {
                SpendCoins(item.Price);
                using var connection = new SqliteConnection(connectionString);
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "UPDATE ShopItems SET IsPurchased = 1 WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", itemId);
                cmd.ExecuteNonQuery();
            }
        }

        public static void EquipItem(int itemId)
        {
            // ابتدا همه را unequip کن
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var cmdUnequip = connection.CreateCommand();
            cmdUnequip.CommandText = "UPDATE ShopItems SET IsEquipped = 0";
            cmdUnequip.ExecuteNonQuery();

            // سپس این یکی را equip کن
            var cmdEquip = connection.CreateCommand();
            cmdEquip.CommandText = "UPDATE ShopItems SET IsEquipped = 1 WHERE Id = @id";
            cmdEquip.Parameters.AddWithValue("@id", itemId);
            cmdEquip.ExecuteNonQuery();
        }

        // ---------- متدهای مربوط به Mute ----------
        public static void EnsureMuteColumn()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "PRAGMA table_info(PlayerData)";
            using var reader = cmd.ExecuteReader();
            bool hasMuteColumn = false;
            while (reader.Read())
            {
                if (reader.GetString(1) == "IsMuted")
                {
                    hasMuteColumn = true;
                    break;
                }
            }
            if (!hasMuteColumn)
            {
                var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE PlayerData ADD COLUMN IsMuted INTEGER DEFAULT 0";
                alterCmd.ExecuteNonQuery();
            }
        }

        public static void SetMute(bool isMuted)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "UPDATE PlayerData SET IsMuted = @mute WHERE Id = 1";
            cmd.Parameters.AddWithValue("@mute", isMuted ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        public static bool GetMute()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT IsMuted FROM PlayerData WHERE Id = 1";
            var result = cmd.ExecuteScalar();
            return result != DBNull.Value && Convert.ToInt32(result) == 1;
        }
    }

    public class ShopItem
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Price { get; set; }
        public bool IsPurchased { get; set; }
        public bool IsEquipped { get; set; }
    }
}