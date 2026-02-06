using task4;

Movie movie = new Movie("Football", "Firdavs", 2020, "Motivate");

Movie movie1 = new Movie("Love", "Firdavs", 2022, "Romantic");
Movie movie2 = new Movie("Dream", "Firdavs", 2025, "Motivate");

MovieCatalog movieCatalog = new MovieCatalog("Movies: ");
movieCatalog.AddMovia(movie);
movieCatalog.AddMovia(movie1);
movieCatalog.AddMovia(movie2);

movieCatalog.ShowAllMovie();
movieCatalog.RemoveMovie(movie1);

movieCatalog.ShowAllMovie();