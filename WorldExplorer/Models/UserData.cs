

namespace WorldExplorer.Models
{
    public class QuizAttempt
    {
        public DateTime Date { get; set; }//stores date data
        public int Score { get; set; }//stores the score
        public int Total { get; set; }//stores the total
    }
    public class UserData
    {
        public List<string> Favourites { get; set; } = new();//gives an empty list so its never null
        public List<QuizAttempt> Attempts { get; set; } = new();//stores all the attempt data
    }
}
