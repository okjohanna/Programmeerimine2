using System;
using System.Collections.Generic;
using System.Linq;

namespace KooliProjekt.Application.Data
{
    public static class SeedData
    {
        private const string PlaceholderPhoto = "/Pictures/product-placeholder.jpg";

        public static void Generate(ApplicationDbContext context)
        {
            if (!context.Categories.Any())
            {
                // ---- Kategooriad (35) ----
                var categoryNames = new[]
                {
                    "Telefonid", "Sülearvutid", "Tahvelarvutid", "Telerid", "Kõrvaklapid",
                    "Kaamerad", "Mängukonsoolid", "Nutikellad", "Väikekodumasinad", "Suurkodumasinad",
                    "Tolmuimejad", "Köögitarvikud", "Mööbel", "Valgustid", "Aiatööriistad",
                    "Elektritööriistad", "Jalgrattad", "Spordivarustus", "Matkavarustus", "Kosmeetika",
                    "Parfüümid", "Raamatud", "Mänguasjad", "Lauamängud", "Kontoritarbed",
                    "Koolitarbed", "Lemmikloomatarbed", "Autotarvikud", "Rõivad", "Jalatsid",
                    "Kotid ja seljakotid", "Ehted", "Toidulisandid", "Kodutekstiil", "Kohv ja tee"
                };

                var categories = categoryNames.Select(n => new Category { Name = n }).ToList();
                context.Categories.AddRange(categories);

                // ---- Tooted (35, iga kategooria kohta üks) ----
                // (nimi, kirjeldus, baashind, soodustus %)
                var productData = new (string Name, string Desc, decimal Price, decimal Discount)[]
                {
                ("Samsung Galaxy A55 5G 128 GB", "6,6\" Super AMOLED ekraan, 50 MP kaamera ja kuni kaks päeva akukestust.", 399.00m, 10),
                ("Lenovo IdeaPad Slim 3 15,6\"", "Kerge sülearvuti kodu ja kooli jaoks: 16 GB mälu, 512 GB SSD.", 549.00m, 0),
                ("Apple iPad 10,9\" 64 GB", "Wi-Fi tahvelarvuti Liquid Retina ekraaniga.", 429.00m, 5),
                ("LG OLED 55\" 4K Smart TV", "OLED-ekraan, webOS ja Dolby Vision tugi.", 1199.00m, 15),
                ("Sony WH-1000XM5 kõrvaklapid", "Juhtmevabad mürasummutavad kõrvaklapid, aku kestab kuni 30 tundi.", 349.00m, 20),
                ("Canon EOS R50 hübriidkaamera", "24 MP kaamera 4K videoga ja 18–45 mm objektiiviga.", 799.00m, 0),
                ("Sony PlayStation 5 Slim", "Mängukonsool 1 TB SSD-ga ja DualSense'i puldiga.", 499.00m, 0),
                ("Garmin Forerunner 265 nutikell", "Jooksukell AMOLED-ekraani ja GPS-iga.", 449.00m, 10),
                ("Philips õhufritüür XXL", "Rasvavaba küpsetamine, 7,3 L maht, 14 programmi.", 189.00m, 25),
                ("Bosch nõudepesumasin 60 cm", "Energiaklass C, 13 nõudekomplekti, vaikne töö.", 599.00m, 5),
                ("Dyson V12 Detect Slim tolmuimeja", "Juhtmevaba tolmuimeja laseriga tolmu tuvastamiseks.", 549.00m, 12),
                ("Tefal Ingenio pannikomplekt 10-osaline", "Eemaldatava käepidemega pannid kõigile pliiditüüpidele.", 129.00m, 0),
                ("Tammest kirjutuslaud 140 cm", "Massiivne tööpind ja kaks sahtlit.", 229.00m, 8),
                ("LED laualamp reguleeritava heledusega", "Kolm värvitemperatuuri, USB-laadimisport.", 39.90m, 0),
                ("Fiskars oksakäärid PowerGear", "Ülekandemehhanismiga käärid kuni 32 mm okstele.", 29.90m, 10),
                ("Makita akutrell 18 V", "Kaks akut, laadija ja kandekohver.", 169.00m, 0),
                ("Maastikuratas 29\" alumiiniumraam", "21 käiku, ketaspidurid, esivedrustus.", 649.00m, 15),
                ("Joogamatt 6 mm", "Libisemiskindel, kergesti puhastatav, 183 × 61 cm.", 24.90m, 0),
                ("Kahekohaline matkatelk", "Veekindel (3000 mm), kaal 2,4 kg.", 119.00m, 20),
                ("Niisutav näokreem 50 ml", "Hüaluroonhapet sisaldav päevakreem igale nahatüübile.", 22.50m, 0),
                ("Naiste parfüümvesi 50 ml", "Lillelis-puuviljane lõhn, püsiv kogu päeva.", 69.00m, 10),
                ("Andrus Kivirähk \"Rehepapp\"", "Eesti kaasaegse kirjanduse klassika, kõvakaaneline väljaanne.", 17.90m, 0),
                ("LEGO Classic 790 osa", "Loovehituskomplekt lastele alates 4. eluaastast.", 39.99m, 15),
                ("Catan lauamäng eestikeelne", "Strateegiamäng 3–4 mängijale, mänguaeg ligikaudu 75 min.", 44.90m, 0),
                ("Prindipaber A4 500 lehte", "80 g/m², valge, sobib laser- ja tindiprinterile.", 5.49m, 0),
                ("Kooli pinal täidetud", "Pliiatsid, kustukummid, joonlaud, teritaja.", 14.90m, 30),
                ("Koera kuivtoit 12 kg", "Täisväärtuslik kana- ja riisitoit keskmist kasvu koertele.", 36.90m, 5),
                ("Auto salongitolmuimeja 12 V", "Kompaktne imur sigaretisüütaja pistikuga.", 24.90m, 0),
                ("Meeste villane kampsun", "Merinovillast, kootud, saadaval suurustes S–XXL.", 59.00m, 25),
                ("Naiste talvesaapad", "Veekindlad, soojasisuga, mitteliibuv tald.", 89.00m, 30),
                ("Matkaseljakott 40 L", "Vihmakaitsega, polsterdatud selg ja puusavöö.", 79.00m, 10),
                ("Hõbedane kaelakee ripatsiga", "925. proovi hõbe, ketipikkus 45 cm.", 49.00m, 0),
                ("D3-vitamiin 2000 IU, 120 kapslit", "Toidulisand, 4-kuune kuur.", 12.90m, 0),
                ("Puuvillane voodipesukomplekt 150×210", "Satiinpuuvill, 2-osaline, tumehall.", 45.00m, 15),
                ("Röstitud kohvioad 1 kg", "Kesktume rösti, Arabica ja Robusta segu.", 21.90m, 0)
                };

                var products = productData
                .Select((p, i) => new Product
                {
                    Name = p.Name,
                    Description = p.Desc,
                    Photo = PlaceholderPhoto,
                    BasePrice = p.Price,
                    DiscountPercentage = p.Discount,
                    Category = categories[i]
                })
                .ToList();
                context.Products.AddRange(products);

                // ---- Tellimused (35) ja read ----
                var random = new Random(42); // fikseeritud seeme -> alati samad andmed
                var statuses = new[] { OrderStatus.Pending, OrderStatus.Paid, OrderStatus.Delivered };

                for (var i = 0; i < 35; i++)
                {
                    var order = new Order { Status = statuses[random.Next(statuses.Length)] };

                    var lineCount = random.Next(1, 4); // 1–3 rida
                    var chosen = products.OrderBy(_ => random.Next()).Take(lineCount).ToList();

                    foreach (var product in chosen)
                    {
                        var unitPrice = Math.Round(product.BasePrice * (100 - product.DiscountPercentage) / 100, 2);

                        order.OrderLines.Add(new OrderLine
                        {
                            Product = product,
                            Quantity = random.Next(1, 4),
                            UnitPrice = unitPrice
                        });
                    }

                    context.Orders.Add(order);
                }

                context.SaveChanges();
            }

            if (!context.Users.Any())
            {
                SeedUsers(context);
                SeedTodoLists(context);
                SeedTodoItems(context);
            }
        }

        private static void SeedUsers(ApplicationDbContext context)
        {
            for (var i = 1; i <= 10; i++)
            {
                var user = new User
                {
                    UserName = $"User {i}",
                    Email = $"user{i}@example.com",
                    PasswordHash = $"PasswordHash{i}"
                };
                context.Users.Add(user);
            }

            context.SaveChanges();
        }

        private static void SeedTodoLists(ApplicationDbContext context)
        {
            for (var i = 1; i <= 10; i++)
            {
                var list = new TodoList
                {
                    Title = $"List {i}",
                    UserId = i
                };
                context.TodoLists.Add(list);
            }

            context.SaveChanges();
        }

        private static void SeedTodoItems(ApplicationDbContext context)
        {
            for (var i = 1; i <= 10; i++)
            {
                var item = new TodoItem
                {
                    Title = $"Item {i}",
                    TodoListId = i
                };
                context.TodoItems.Add(item);
            }

            context.SaveChanges();
        }
    }
}
