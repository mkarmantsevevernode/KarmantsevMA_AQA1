using System;
using System.Linq;
using System.Text.RegularExpressions;
using FluentAssertions;
using FluentAssertions.Execution;
using KarmantsevMA_AQA1.DTO.UsersDataDTO;
using KarmantsevMA_AQA1.Utils;
using NUnit.Framework;

namespace KarmantsevMA_AQA1.Tests
{
    public class UsersDataTests
    {
        // Примерные границы координат Швеции (широта/долгота)
        private const double SwedenMinLat = 55.0;
        private const double SwedenMaxLat = 69.1;
        private const double SwedenMinLng = 10.5;
        private const double SwedenMaxLng = 24.2;

        private UsersRootDTO usersRoot;

        [OneTimeSetUp]
        public void Setup()
        {
            usersRoot = JsonFileReader.ReadAndDeserialize<UsersRootDTO>("UsersData.json");
        }

        [Test]
        public void Test2_1_UsersCountShouldBe10()
        {
            usersRoot.Data.Should().HaveCount(10);
        }

        [Test]
        public void Test2_2_FirstUserShouldBeAliceJohnson()
        {
            var firstUser = usersRoot.Data.First();

            firstUser.Profile.FullName.Should().Be("Alice Johnson");
        }

        [Test]
        public void Test2_3_AllIdsShouldBeUnique()
        {
            var ids = usersRoot.Data.Select(u => u.Id).ToList();

            ids.Should().OnlyHaveUniqueItems();
        }

        [Test]
        public void Test2_4_AtLeastOnePremiumUserShouldExist()
        {
            usersRoot.Data.Should().Contain(u => u.Profile.Tags.Contains("premium"));
        }

        [Test]
        public void Test2_5_AllUsersShouldHaveNonEmptyCity()
        {
            usersRoot.Data.Should().OnlyContain(u => !string.IsNullOrWhiteSpace(u.Profile.Address.City));
        }

        [Test]
        public void Test2_6_AtLeastOneUserFromStockholmShouldExist()
        {
            usersRoot.Data.Should().Contain(u => u.Profile.Address.City == "Stockholm");
        }

        [Test]
        public void Test2_7_AllUsersAgeShouldBeInRange18To60()
        {
            usersRoot.Data.Should().OnlyContain(u => u.Profile.Age >= 18 && u.Profile.Age <= 60);
        }

        [Test]
        public void Test2_8_AtLeastOneAdminShouldExist()
        {
            usersRoot.Data.Should().Contain(u => u.Roles.Contains("admin"));
        }

        // Задачи со звёздочкой

        [Test]
        public void Test3_AllUsersCoordinatesShouldBeWithinSweden()
        {
            using (new AssertionScope())
            {
                foreach (var user in usersRoot.Data)
                {
                    var geo = user.Profile.Address.Geo;

                    geo.Lat.Should().BeInRange(SwedenMinLat, SwedenMaxLat,
                        $"user {user.Id} lat should be within Sweden");
                    geo.Lng.Should().BeInRange(SwedenMinLng, SwedenMaxLng,
                        $"user {user.Id} lng should be within Sweden");
                }
            }
        }

        [Test]
        public void Test4_AllStreetsShouldMatchFormatRules()
        {
            // улица начинается с буквы и содержит номер дома где-то в строке
            var streetPattern = new Regex(@"^[A-Za-zÅÄÖåäö].*\d+$");
            // улица не должна состоять только из цифр
            var onlyDigitsPattern = new Regex(@"^\d+$");

            using (new AssertionScope())
            {
                foreach (var user in usersRoot.Data)
                {
                    var street = user.Profile.Address.Street;

                    streetPattern.IsMatch(street).Should().BeTrue(
                        $"user {user.Id} street '{street}' should start with a letter and contain a house number");
                    onlyDigitsPattern.IsMatch(street).Should().BeFalse(
                        $"user {user.Id} street '{street}' should not consist only of digits");
                }
            }
        }
    }
}