using DarkTalesWebServer.DataAccess;
using Xunit;

namespace DarkTalesWebServer.Tests
{
    public class CardDaoTests
    {
        [Fact]
        public void GetAllCards_ShouldReturnDataFromDb()
        {
            var dao = new CardDao();

            var cards = dao.GetAllCards();

            Assert.NotNull(cards); 
            Assert.True(cards.Count > 0); 
        }
    }
}
