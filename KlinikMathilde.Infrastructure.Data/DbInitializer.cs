using KlinikMathilde.Core.Entities;
using KlinikMathilde.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace KlinikMathilde.Infrastructure.Data
{
    public class DbInitializer : IDbInitializer
    {
        private readonly IAuthenticationHelper authenticationHelper;

        public DbInitializer(IAuthenticationHelper helper)
        {
            this.authenticationHelper = helper;
        }

        public void SeedDb(ClinicContext context)
        {

            if (context.Database.EnsureCreated())
            {
                List<Category> categories = new List<Category>
                {
                    new Category
                    {

                        Name = "Fodpleje",
                        Description = "Lækre behandlinger for dine fødder",
                        ImageUrl = "assets/img/treatments/feetcircle.png",
                        IsActive = true
                    },
                    new Category
                    {
                        Name = "Bryn og vipper",
                        Description = "Stort udvalg af behandlinger til dine øjne",
                        ImageUrl = "assets/img/treatments/eyecircle.png",
                        IsActive = true
                    },
                    new Category
                    {
                        Name = "Ansigtsbehandlinger", 
                        Description = "Udsøgt omsorg til dit ansigt",
                        ImageUrl = "assets/img/treatments/facecircle.png",
                        IsActive = true
                    },
                    new Category
                    {
                        Name = "RandomInaktivBehandling",
                        Description = "test",
                        ImageUrl = "assets/img/treatments/facecircle.png",
                        IsActive = false
                    },
                    new Category
                    {
                        Name = "RandomInaktivBehandling2",
                        Description = "test",
                        ImageUrl = "assets/img/treatments/facecircle.png",
                        IsActive = false
                    },
                };
                context.Categories.AddRange(categories);
                List<Treatment> treatments = new List<Treatment>
                {
                    new Treatment
                    {
                        Name = "Oxygen ansigtsbehandling",
                        Description = "Afrensning, hudanalyse, peeling, let ansigtsmassage, maske og afsluttende creme – denne behandling indeholder ikke dybderens.",
                        Duration = 20,
                        Price = 180,
                        Category = categories[0],
                        IsActive = true
                    },
                    new Treatment {
                    Name = "Luksusansigtsbehandling",
                    Description = "Afrensning, hudanalyse, peeling, dybderens, ansigtsmassage inkl. skulder & nakke, maske, serum øjencreme og afsluttende creme.",
                    Duration = 20,
                    Price = 220,
                    Category = categories[1],
                    IsActive = true
                    },
                    new Treatment {
                    TreatmentId = 3,
                    Name = "test",
                    Description = " asdasdasdasdasd Afrensning, hudanalyse, peeling, dybderens, ansigtsmassage inkl. skulder & nakke, maske, serum øjencreme og afsluttende creme.",
                    Duration = 2022,
                    Price = 2203,
                    Category = categories[2],
                    IsActive = true
                    },
                    new Treatment {
                        TreatmentId = 4,
                        Name = "InaktivTest1",
                        Description = " asdasdasdasdasd Afrensning, hudanalyse, peeling, dybderens, ansigtsmassage inkl. skulder & nakke, maske, serum øjencreme og afsluttende creme.",
                        Duration = 2022,
                        Price = 2203,
                        Category = categories[2],
                        IsActive = false
                    },
                    new Treatment {
                        TreatmentId = 5,
                        Name = "InaktivTest2",
                        Description = " asdasdasdasdasd Afrensning, hudanalyse, peeling, dybderens, ansigtsmassage inkl. skulder & nakke, maske, serum øjencreme og afsluttende creme.",
                        Duration = 2022,
                        Price = 2203,
                        Category = categories[2],
                        IsActive = false
                        
                    }
                };

                context.Treatments.AddRange(treatments);

                WebpageSection section = new WebpageSection { Section = "banner", Content = "Great offers on treatments this week" };
                WebpageSection s1 = new WebpageSection { Section = "carousel", Content = "Overskrift1¤Gode tilbud hele julen¤Overskrift2¤10% på alt fodpleje¤Overskrift3¤Åbent helt indtil nytår" };

                string password = "1234";
                byte[] passwordHashJoe, passwordSaltJoe, passwordHashAnn, passwordSaltAnn, passwordHashBrian, passwordSaltBrian;
                authenticationHelper.CreatePasswordHash(password, out passwordHashJoe, out passwordSaltJoe);
                authenticationHelper.CreatePasswordHash(password, out passwordHashAnn, out passwordSaltAnn);
                authenticationHelper.CreatePasswordHash(password, out passwordHashBrian, out passwordSaltBrian);

                List<User> users = new List<User>
            {
                    new User {
                    Name = "Kaj",
                    Email = "test1@test.dk",
                    Phonenumber=43434343,
                    PasswordHash = passwordHashJoe,
                    PasswordSalt = passwordSaltJoe,
                    IsAdmin = false,
                    IsActivated = true
                },
                    new User {
                        Name = "Michael",
                        Email = "test2@test.dk",
                         Phonenumber=43434343,
                PasswordHash = passwordHashAnn,
                        PasswordSalt = passwordSaltAnn,
                        IsAdmin = false,
                    IsActivated = true
                },
                    new User {
                        Name = "Brian",
                        Email = "test2@test.dk",
                        PasswordHash = passwordHashBrian,
                         Phonenumber=43434343,
                PasswordSalt = passwordSaltBrian,
                        IsAdmin = false,
                    IsActivated = false
                }
        };

                context.Users.AddRange(users);
                BookingLine bLine = new BookingLine { Price = 180, TreatmentId = 1 };
                BookingLine bLine3 = new BookingLine { Price = 180, TreatmentId = 2 };
                BookingLine bLine2 = new BookingLine { Price = 180, TreatmentId = 2 };

                BookingLine bLine4 = new BookingLine { Price = 250, TreatmentId = 1 };
                context.Bookings.Add(new Booking
                {
                    Duration = 30,
                    BookingDate = DateTime.Now,
                    BookingLines = new List<BookingLine> { bLine,bLine3 },
                    StartTime = new DateTime(2017, 12, 2, 14, 0, 0),
                    TotalPrice = 360,
                    User = users[0]
                }); ;
                context.Bookings.Add(new Booking
                {
                    Duration = 60,
                    BookingDate = DateTime.Now,
                    BookingLines = new List<BookingLine> { bLine2 },
                    StartTime = new DateTime(2017, 12, 2, 15, 0, 0),
                    TotalPrice = 180,
                    User = users[1]
                }); ;
                context.Bookings.Add(new Booking
                {
                    Duration = 100,
                    BookingDate = DateTime.Now,
                    BookingLines = new List<BookingLine> { bLine4 },
                    StartTime = DateTime.Now.AddHours(24).AddMinutes(15),
                    TotalPrice = 250,
                    User = users[0]
                }); ; ; ;
                context.WebpageSections.Add(section);
                context.WebpageSections.Add(s1);
                context.SaveChanges();
            }
        }
    }
}
