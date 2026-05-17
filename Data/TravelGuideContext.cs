using Microsoft.EntityFrameworkCore;
using PKS_4.Models;

namespace PKS_4.Data;

public class TravelGuideContext : DbContext
{
    public TravelGuideContext(DbContextOptions<TravelGuideContext> options)
        : base(options)
    {
    }

    public DbSet<City> Cities => Set<City>();

    public DbSet<Attraction> Attractions => Set<Attraction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<City>()
            .HasMany(city => city.Attractions)
            .WithOne(attraction => attraction.City)
            .HasForeignKey(attraction => attraction.CityId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<City>().HasData(
            new City
            {
                Id = 1,
                Name = "Санкт-Петербург",
                Region = "Северо-Западный федеральный округ",
                Population = 5600000,
                History = "Санкт-Петербург основан Петром I в 1703 году и долгое время был столицей Российской империи. Город известен архитектурными ансамблями, каналами, музеями и богатой культурной историей.",
                CoatOfArmsUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/1/1a/Coat_of_Arms_of_Saint_Petersburg_%282003%29.svg/256px-Coat_of_Arms_of_Saint_Petersburg_%282003%29.svg.png",
                PhotoUrl = "https://images.unsplash.com/photo-1556610961-2fecc5927173?auto=format&fit=crop&w=1200&q=80"
            },
            new City
            {
                Id = 2,
                Name = "Казань",
                Region = "Республика Татарстан",
                Population = 1315000,
                History = "Казань - один из древнейших городов России, крупный культурный, образовательный и туристический центр. В городе гармонично сочетаются русские и татарские традиции.",
                CoatOfArmsUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/43/Coat_of_Arms_of_Kazan.svg/256px-Coat_of_Arms_of_Kazan.svg.png",
                PhotoUrl = "https://images.unsplash.com/photo-1570032257806-7272438f38da?auto=format&fit=crop&w=1200&q=80"
            },
            new City
            {
                Id = 3,
                Name = "Сочи",
                Region = "Краснодарский край",
                Population = 466000,
                History = "Сочи - главный курортный город России на берегу Черного моря. Он известен мягким климатом, горными пейзажами, олимпийским наследием и природными маршрутами.",
                CoatOfArmsUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4b/Coat_of_Arms_of_Sochi.svg/256px-Coat_of_Arms_of_Sochi.svg.png",
                PhotoUrl = "https://images.unsplash.com/photo-1601639565528-1a5f30ad9569?auto=format&fit=crop&w=1200&q=80"
            });

        modelBuilder.Entity<Attraction>().HasData(
            new Attraction
            {
                Id = 1,
                CityId = 1,
                Name = "Государственный Эрмитаж",
                ShortDescription = "Один из крупнейших художественных и культурно-исторических музеев мира.",
                History = "Коллекция Эрмитажа начала формироваться при Екатерине II. Сегодня музейный комплекс занимает несколько исторических зданий, включая Зимний дворец.",
                PhotoUrl = "https://images.unsplash.com/photo-1613403512969-9b8d1c9d7230?auto=format&fit=crop&w=1200&q=80",
                WorkingHours = "Вт, Чт-Вс: 11:00-19:00; Ср, Пт: 11:00-20:00; Пн - выходной",
                TicketPrice = "от 500 руб."
            },
            new Attraction
            {
                Id = 2,
                CityId = 1,
                Name = "Петропавловская крепость",
                ShortDescription = "Историческое ядро Санкт-Петербурга на Заячьем острове.",
                History = "Крепость была заложена в 1703 году и стала первым сооружением будущего города. Сейчас это музейный комплекс с собором и выставками.",
                PhotoUrl = "https://images.unsplash.com/photo-1601484530630-fb90c121d140?auto=format&fit=crop&w=1200&q=80",
                WorkingHours = "Ежедневно: 10:00-20:00",
                TicketPrice = "территория бесплатно, музеи - по отдельным билетам"
            },
            new Attraction
            {
                Id = 3,
                CityId = 2,
                Name = "Казанский кремль",
                ShortDescription = "Объект всемирного наследия ЮНЕСКО и главная историческая крепость города.",
                History = "Кремль объединяет памятники разных эпох, включая мечеть Кул-Шариф и Благовещенский собор. Он отражает многовековую историю Казани.",
                PhotoUrl = "https://images.unsplash.com/photo-1590856029826-c7a73142bbf1?auto=format&fit=crop&w=1200&q=80",
                WorkingHours = "Территория: ежедневно, круглосуточно; музеи - по расписанию",
                TicketPrice = "территория бесплатно"
            },
            new Attraction
            {
                Id = 4,
                CityId = 2,
                Name = "Улица Баумана",
                ShortDescription = "Пешеходная улица с кафе, сувенирными лавками и городскими скульптурами.",
                History = "Улица формировалась как торговый центр города и сегодня остается популярным маршрутом для прогулок по исторической части Казани.",
                PhotoUrl = "https://images.unsplash.com/photo-1579541122445-3f6092166cf3?auto=format&fit=crop&w=1200&q=80",
                WorkingHours = "Круглосуточно",
                TicketPrice = "бесплатно"
            },
            new Attraction
            {
                Id = 5,
                CityId = 3,
                Name = "Олимпийский парк",
                ShortDescription = "Современный парк с олимпийскими объектами, фонтанами и прогулочными зонами.",
                History = "Парк построен к зимним Олимпийским играм 2014 года и стал одной из главных туристических площадок Сочи.",
                PhotoUrl = "https://images.unsplash.com/photo-1612637968894-660373e23b03?auto=format&fit=crop&w=1200&q=80",
                WorkingHours = "Ежедневно: 08:00-24:00",
                TicketPrice = "вход бесплатно"
            },
            new Attraction
            {
                Id = 6,
                CityId = 3,
                Name = "Дендрарий",
                ShortDescription = "Парк с коллекцией субтропических растений и видами на город.",
                History = "Сочинский дендрарий основан в конце XIX века и содержит растения из разных регионов мира. Это один из символов курортного города.",
                PhotoUrl = "https://images.unsplash.com/photo-1500530855697-b586d89ba3ee?auto=format&fit=crop&w=1200&q=80",
                WorkingHours = "Ежедневно: 09:00-18:00",
                TicketPrice = "от 320 руб."
            });
    }
}
