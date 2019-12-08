using System;
using System.Collections.Generic;
using KlinikMathilde.Core.Entities;
using KlinikMathilde.Infrastructure.Data;
using KlinikMathilde.UI.RestAPI.AuthenticationHelper;

namespace KlinikMathilde.UI.RestAPI.DbInitializer
{
    public class DbInitializer : IDbInitializer
    {
        private readonly IAuthenticationHelper _authenticationHelper;

        public DbInitializer(IAuthenticationHelper helper)
        {
            _authenticationHelper = helper;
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
                        ImageUrl = "assets/img/treatments/feetcircle.png"
                    },
                    new Category
                    {
                        Name = "Bryn, vipper og make-up",
                        Description = "Stort udvalg af behandlinger til dine øjne",
                        ImageUrl = "assets/img/treatments/eyecircle.png",
                    },
                    new Category
                    {
                        Name = "Ansigtsbehandlinger",
                        Description = "Udsøgt omsorg til dit ansigt",
                        ImageUrl = "assets/img/treatments/facecircle.png"
                    },
                    new Category
                    {
                        Name = "Massage og kropsbehandlinger",
                        Description = "Godt for sjælden",
                        ImageUrl = "assets/img/treatments/massagecircle.png"
                    },
                    new Category
                    {
                        Name = "Voksbehandlinger",
                        Description = "Få den udsøgte glatte hud med en voksbehandling",
                        ImageUrl = "assets/img/treatments/waxcircle.png"
                    }

                };
                context.Categories.AddRange(categories);
                List<Treatment> treatments = new List<Treatment>
                {
                    new Treatment
                    {
                        Name = "Oxygen ansigtsbehandling",
                        Description = "Afrensning, hudanalyse, peeling, dybderens, oxygen maskinens 3 funktioner og afsluttende creme.",
                        Duration = 60,
                        Price = 600,
                        Category = categories[2],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Luksusansigtsbehandling",
                        Description = "Afrensning, hudanalyse, peeling, dybderens, ansigtsmassage inkl. skulder & nakke, maske, serum øjencreme og afsluttende creme.",
                        Duration = 90,
                        Price = 600,
                        Category = categories[2],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Basis ansigtsbehandling",
                        Description = "Afrensning, hudanalyse, peeling, let ansigtsmassage, maske og afsluttende creme – denne behandling indeholder ikke dybderens.",
                        Duration = 60,
                        Price = 480,
                        Category = categories[2],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Hudscanning med produktvejledning",
                        Description = "Få en scanning af din hud samt hudanalyse og produktvejledning.",
                        Duration = 30,
                        Price = 200,
                        Category = categories[2],
                        IsActive = false
                    },
                    new Treatment {
                        Name = "Lash Lift vippebuk inkl. farvning af vipper",
                        Description = "Ønsker du ikke kunstigt påsatte vipper, men et mere naturligt look, hvor dine naturlige vipper synes længere og mere voluminøse? Så er Lash Lift helt sikkert noget for dig.",
                        Duration = 45,
                        Price = 450,
                        Category = categories[1],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Lash Lift vippebuk ",
                        Description = "Ønsker du ikke kunstigt påsatte vipper, men et mere naturligt look, hvor dine naturlige vipper synes længere og mere voluminøse? Så er Lash Lift helt sikkert noget for dig.",
                        Duration = 30,
                        Price = 400,
                        Category = categories[1],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Farvning af vipper & bryn inkl. retning",
                        Description = "Et flot naturligt vippebuk til dine vipper som holder 5-8 uger.",
                        Duration = 15,
                        Price = 200,
                        Category = categories[1],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Dag make-up",
                        Description = "Et flot naturligt look, kun med de bedste produkter",
                        Duration = 15,
                        Price = 300,
                        Category = categories[1],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Fodbehandling",
                        Description = "Fodbehandlingen begynder med et lunt og blødgørende fodbad. Derefter beskæres og slibes den hårde hud og eventuelle ligtorne fjernes. Neglene klippes og slibes. Behandlingen afsluttes med cremepleje.",
                        Duration = 30,
                        Price = 365,
                        Category = categories[0],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Luksus fodbehandling",
                        Description = "Fodbehandlingen begynder med et lunt og blødgørende fodbad. Derefter beskæres og slibes den hårde hud og eventuelle ligtorne fjernes. Neglene klippes og slibes. Afsluttes med en lækker creme samt afslappende massage af fødder og underben.",
                        Duration = 45,
                        Price = 415,
                        Category = categories[0],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Kinesisk fodmassage",
                        Description = "Behandlingen starter med et varmt fodbad med kinesiske urter. Samtidig gives en ansigts massage Denne kombination sammen med meridianmassagen understøtter kroppens egen selv helbredende kræfter og udrensning.",
                        Duration = 45,
                        Price = 450,
                        Category = categories[0],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Wellness massage, ansigts-, nakke og skuldre",
                        Description = "Massagen er en blid massageform, som giver mulighed for at koble af fra hverdagens stress og jag. En ren selv forkælelse for krop og sjæl.",
                        Duration = 30,
                        Price = 300,
                        Category = categories[3],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Wellness rygmassage",
                        Description = "Massagen er en blid massageform, som giver mulighed for at koble af fra hverdagens stress og jag. En ren selv forkælelse for krop og sjæl.",
                        Duration = 30,
                        Price = 300,
                        Category = categories[3],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Bambusmassage",
                        Description = "En massage der stimulerer det neuromuskulære system og giver en afslappende virkning, samt virker mod ødemer og cellulite. Den booster hudens fedt-fugtbalance og er genaktiverende. Massagen er dybere og mere fast end almindelig massage, og giver en dyb følelse af afslapning og velvære, reducerer stress og lindrer smerter.",
                        Duration = 60,
                        Price = 500,
                        Category = categories[3],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Hotstone massage",
                        Description = "Massagen er en luksuriøs og effektiv massageteknik, der har været anvendt igennem mange tusinde år i japanske og kinesiske behandlinger. Massagen er en dyb forkælelse for krop og sjæl. Varmen fra stenene strømmer rundt i kroppen og trænger dybt ned i musklerne, hvilket giver en dyb blødgørende og afslappende effekt, der langsomt fjerner infiltrationerne.",
                        Duration = 60,
                        Price = 650,
                        Category = categories[3],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Fysiurgisk massage",
                        Description = "Fysiurgisk massage, er en dybdegående massageform som afspænder muskler og led og øger blodcirkulationen i musklerne. Det er muligt at ønske fokus på et specifikt muskelområde eks. nakke/skulder.",
                        Duration = 20,
                        Price = 200,
                        Category = categories[3],
                        IsActive = false
                    },
                    new Treatment {
                        Name = "Overlæbe eller hage",
                        Description = "Berig din hverdag og få fjernet uønsket hårvækst med en varm voksbehandling af høj kvalitet. ",
                        Duration = 15,
                        Price = 100,
                        Category = categories[4],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Overlæbe, hage og kind",
                        Description = "Få fjernet uønsket hårvækst",
                        Duration = 30,
                        Price = 200,
                        Category = categories[4],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Underben",
                        Description = "Berig din hverdag og få fjernet uønsket hårvækst med en varm voksbehandling af høj kvalitet.",
                        Duration = 25,
                        Price = 275,
                        Category = categories[4],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Bikini-linie",
                        Description = "Berig din hverdag og få fjernet uønsket hårvækst med en varm voksbehandling af høj kvalitet.",
                        Duration = 30,
                        Price = 180,
                        Category = categories[4],
                        IsActive = true
                    },
                    new Treatment {
                        Name = "Hollywood",
                        Description = "Berig din hverdag og få fjernet uønsket hårvækst med en varm voksbehandling af høj kvalitet.",
                        Duration = 30,
                        Price = 180,
                        Category = categories[4],
                        IsActive = false
                    }
                };

                context.Treatments.AddRange(treatments);

                WebpageSection section = new WebpageSection { Section = "banner", Content = "20% på alle voksbehandlinger denne uge" };
                WebpageSection s1 = new WebpageSection { Section = "carousel", Content = "December er kommet¤Gode tilbud hele julen¤Gode tilbud¤10% på alt fodpleje¤Nye åbningstider¤Åbent helt indtil nytår" };

                context.WebpageSections.Add(section);
                context.WebpageSections.Add(s1);

                string password = "1234";
                byte[] passwordHashJoe, passwordSaltJoe, passwordHashAnn, passwordSaltAnn, passwordHashBrian, passwordSaltBrian;
                _authenticationHelper.CreatePasswordHash(password, out passwordHashJoe, out passwordSaltJoe);
                _authenticationHelper.CreatePasswordHash(password, out passwordHashAnn, out passwordSaltAnn);
                _authenticationHelper.CreatePasswordHash(password, out passwordHashBrian, out passwordSaltBrian);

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
                        Email = "test3@test.dk",
                        PasswordHash = passwordHashBrian,
                         Phonenumber=43434343,
                PasswordSalt = passwordSaltBrian,
                        IsAdmin = true,
                    IsActivated = true
                }
        };

                context.Users.AddRange(users);
                //BookingLine bLine = new BookingLine { Price = 180, TreatmentId = 1 };
                //BookingLine bLine3 = new BookingLine { Price = 180, TreatmentId = 2 };
                //BookingLine bLine2 = new BookingLine { Price = 180, TreatmentId = 2 };

                //BookingLine bLine4 = new BookingLine { Price = 250, TreatmentId = 1 };
                //context.Bookings.Add(new Booking
                //{
                //    Duration = 30,
                //    BookingDate = DateTime.Now,
                //    BookingLines = new List<BookingLine> { bLine, bLine3 },
                //    StartTime = DateTime.Now.AddHours(25).AddMinutes(15),
                //    TotalPrice = 999,
                //    User = users[0]
                //});
                //context.Bookings.Add(new Booking
                //{
                //    Duration = 60,
                //    BookingDate = DateTime.Now,
                //    BookingLines = new List<BookingLine> { bLine2 },
                //    StartTime = DateTime.Now.AddHours(23).AddMinutes(15),
                //    TotalPrice = 111,
                //    User = users[0]
                //});
                //context.Bookings.Add(new Booking
                //{
                //    Duration = 100,
                //    BookingDate = DateTime.Now,
                //    BookingLines = new List<BookingLine> { bLine4 },
                //    StartTime = DateTime.Now.AddHours(26).AddMinutes(15),
                //    TotalPrice = 888,
                //    User = users[0]
                //});

                //context.Bookings.Add(new Booking
                //{
                //    Duration = 100,
                //    BookingDate = DateTime.Now,
                //    BookingLines = new List<BookingLine> { bLine4 },
                //    StartTime = DateTime.Now.AddMinutes(-5),
                //    TotalPrice = 888,
                //    User = users[0]
                //});


                //Make available work days
                Workday day0 = new Workday
                {
                    StartingHours = new DateTime(2019, 12, 15, 8, 0, 0),
                    EndingHours = new DateTime(2019, 12, 15, 16, 0, 0)
                };


                WorkBreak b1 = new WorkBreak
                {
                    BreakStart = new DateTime(2019, 12, 16, 11, 30, 0),
                    BreakEnd = new DateTime(2019, 12, 16, 12, 0, 0)
                };
                Workday day = new Workday
                {
                    Breaks = new List<WorkBreak> { b1 },
                    StartingHours = new DateTime(2019, 12, 16, 8, 0, 0),
                    EndingHours = new DateTime(2019, 12, 16, 16, 0, 0)
                };

                WorkBreak b2 = new WorkBreak
                {
                    BreakStart = new DateTime(2019, 12, 17, 11, 30, 0),
                    BreakEnd = new DateTime(2019, 12, 17, 12, 0, 0)
                };
                WorkBreak b3 = new WorkBreak
                {
                    BreakStart = new DateTime(2019, 12, 17, 13, 30, 0),
                    BreakEnd = new DateTime(2019, 12, 17, 14, 0, 0)
                };
                Workday day2 = new Workday
                {
                    Breaks = new List<WorkBreak> { b2, b3 },
                    StartingHours = new DateTime(2019, 12, 17, 8, 0, 0),
                    EndingHours = new DateTime(2019, 12, 17, 16, 0, 0)
                };

                Workday day3 = new Workday
                {
                    StartingHours = new DateTime(2019, 12, 18, 8, 0, 0),
                    EndingHours = new DateTime(2019, 12, 18, 16, 0, 0)
                };

                WorkBreak b4 = new WorkBreak
                {
                    BreakStart = new DateTime(2019, 12, 19, 8, 30, 0),
                    BreakEnd = new DateTime(2019, 12, 19, 9, 0, 0)
                };
                Workday day4 = new Workday
                {
                    Breaks = new List<WorkBreak> { b4 },
                    StartingHours = new DateTime(2019, 12, 19, 8, 0, 0),
                    EndingHours = new DateTime(2019, 12, 19, 10, 0, 0)
                };

                for (int i = 0; i < 23; i++)
                {
                    context.Users.Add(new User { Name = "Test" + i, Email = "test@mail2.dk", Phonenumber = i });
                }

                context.Workdays.AddRange(day0, day, day2, day3, day4);
                context.SaveChanges();
            }
        }
    }
}
