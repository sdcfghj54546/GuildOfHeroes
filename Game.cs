public class Game
{
    public string Title;
    public string Genre;
    public int Year;
    public bool Complete;
    private double _rating;

public double Rating
    {
        get { return _rating; }
        private set
        {
            if (value < 0 || value > 10)
            {
                _rating = 0; 
                return;
            }
            _rating = value;
        }
    }


    public void ChangeRating(double newRating)
    {
        if (newRating < 0 || newRating > 10)
        {
            return;
        }

        Rating = newRating;
    }

    public Game(string title, string genre, int year, double rating)
    {
        Title = title;
        Genre = genre;
        Year = year;
        Rating = rating;
        Complete = false;
    }
}