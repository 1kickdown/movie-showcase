using Bogus.DataSets;

namespace MovieShowcase.Generation;


public record Card(string Text, double At, double Length, string Animation, double Param);

public record Trailer(double Duration, double PosterTime, Shot[] Shots, Card[] Cards, Music Music);