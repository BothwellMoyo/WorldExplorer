using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.ViewModels
{
    public class QuizViewModel:ObservableObject
    {
        //question
        //four answer options
        //score properties
        //isPlaying, isFinished
        // decide which panel is visible

        private int _score = 0, _questionNumber=0;
        private string _correctCapital = "",_scoreText="";
        StorageService storage = new();
        private List<Country> _questions = new();
        private List<Country> _pool = new();
        private string _questionText= "", _option1="", _option2="", _option3="", _option4="",_summary="";
        private bool _isPlaying = false,_isFinished=false;
        private ObservableCollection<QuizAttempt> _history = new();

        public Command<string> AnswerCommand { get; }
        public Command RestartCommand { get; }

        public QuizViewModel()
        {
            AnswerCommand = new Command<string>(Answer);
            //restarting quiz
            RestartCommand = new Command(async () => StartQuiz());
        }
        public ObservableCollection<QuizAttempt> History
        {
            get => _history;
            set
            {
                _history = value;
                OnPropertyChanged();
            }
        }

        public bool IsPlaying
        {
            get => _isPlaying;
            set
            {
                _isPlaying = value;
                OnPropertyChanged();
            }
        }
        public bool IsFinished
        {
            get => _isFinished;
            set
            {
                _isFinished = value;
                OnPropertyChanged();
            }
        }
        public int Score
        {
            get => _score;
            set
            {
                _score = value;
                OnPropertyChanged();
            }
        }
        public string QuestionText
        {
            get => _questionText;
            set
            {
                _questionText = value;
                OnPropertyChanged();
            }
        }
        public string Option1
        {
            get => _option1;
            set
            {
                _option1 = value;
                OnPropertyChanged();
            }
        }
        public string Option2
        {
            get => _option2;
            set
            {
                _option2 = value;
                OnPropertyChanged();
            }
        }
        public string Option3
        {
            get => _option3;
            set
            {
                _option3 = value;
                OnPropertyChanged();
            }
        }
        public string Option4
        {
            get => _option4;
            set
            {
                _option4 = value;
                OnPropertyChanged();
            }
        }
        public string ScoreText
        {
            get => _scoreText;
            set
            {
                _scoreText = value;
                OnPropertyChanged();
            }
        }
        public string Summary
        {
            get => _summary;
            set
            {
                _summary = value;
                OnPropertyChanged();
            }
        }
        //start quiz
        //keep only countries that have a capital
        //read the quiz length from settings
        //pick that many different random countries as the questions

        public async Task StartQuiz()
        {
            List<Country> countries = await storage.GetCountriesAsync();
            //new questions every time its called
            _pool = new();
            foreach (Country country in countries)
            {
                if (country.HasCapital)
                {
                    _pool.Add(country);
                }
            }
            if (_pool.Count < 4)
            {
                Summary = "Not enough questions";
                IsPlaying = false;
                IsFinished = true;
                return;
            }
            //reading quiz length from the settings, never more than _pool.count
            //fill questions with different random countries from _pool
            int quizLength = storage.LoadSettings().QuizLength;
            if (quizLength > _pool.Count)
            {
                quizLength = _pool.Count;
            }
            //new set of questions every time quiz starts
            _questions = new List<Country>();
            //random questions taken from pool
            Random _random = new Random();
            while (_questions.Count < quizLength)
            {
                Country country = _pool[_random.Next(_pool.Count)];
                //if the country is not in the list then add
                if (!_questions.Contains(country))
                {
                    _questions.Add(country);
                }
            }
            _questionNumber = 0;
            _score = 0;
            ScoreText = "Score :0";
            History = new ObservableCollection<QuizAttempt>(storage.LoadUserData().Attempts);
            IsFinished = false;
            IsPlaying = true;
            ShowQuestions();//show the questions
        }
        //building one multiple choice question
        //pick theree wrong capitals from other countries then insert the correct capital at random position
        //so that the answers appear in a different order each time
        private void ShowQuestions()
        {
            //getting the correct capital
            _correctCapital = _questions[_questionNumber].CapitalText;
            //displaying the message
            QuestionText = $"Question {_questionNumber+1} of {_questions.Count}: What is the capital of " + _questions[_questionNumber].DisplayName;
            //storing 3 random capital options
            List<string> options = new();
            Random _random = new Random();
            //stopping at 3 capitals
            while (options.Count < 3)
            {
                string capital = _pool[_random.Next(_pool.Count)].CapitalText;
                //if capital isnt equal to the correct capital and is not in the options list
                if (capital != _correctCapital && !options.Contains(capital))
                {
                    //adding to the list
                    options.Add(capital);
                }
            }
            //inserts the correct capital between 0 and 4
            options.Insert(_random.Next(4), _correctCapital);
            Option1 = options[0];
            Option2 = options[1];
            Option3 = options[2];
            Option4 = options[3];
        }

        //if choice equals _correctCapital add 1 to _score and update Text
        public void Answer(string choice)
        {
            if (choice == _correctCapital)
            {
                _score++;
                ScoreText = $"Score: {_score}";
            }
            //move on to next question
            _questionNumber++;
            if (_questionNumber >= _questions.Count)
            {
                FinishQuiz();
            }
            else
            {
                ShowQuestions();
            }
        }
        //load user data, create a quiz attempts(date now, score, total)
        //add it to attempts and save
        public void FinishQuiz()
        {
            UserData userData = storage.LoadUserData();
            QuizAttempt attempt = new QuizAttempt();
            attempt.Date = DateTime.Now;
            attempt.Score = _score;
            attempt.Total = _questions.Count;
            userData.Attempts.Add(attempt);
            storage.SaveUserData(userData);

            //storing best score and total score and getting average
            int bestScore = 0, totalScore =0;
            foreach (QuizAttempt attempts in userData.Attempts)
            {
                totalScore += attempts.Score;
                if (attempts.Score > bestScore)
                {
                    bestScore = attempts.Score;
                }
            }
            double averageScore = (double)totalScore / (double)userData.Attempts.Count;
            Summary = $"You scored: {_score}, Your best score is: {bestScore}\n Your average score: {averageScore.ToString("F1")}\n";
            //updating attempts
            History = new ObservableCollection<QuizAttempt>(userData.Attempts);
            IsPlaying = false;
            IsFinished = true;
        }
    }
}
