using Avalonia.Controls;
using LibVLCSharp.Shared;
using System;
using System.Runtime.Serialization.Formatters;

namespace RavensRestVideoPlayer.Views;

public partial class MainWindow : Window
{
    private LibVLC libVLC;
    private MediaPlayer mediaPlayer;


    public MainWindow()
    {
        InitializeComponent();

        Core.Initialize();

        libVLC = new LibVLC();
        mediaPlayer = new MediaPlayer(libVLC);


        Opened += OnWindowOpened;
        
    }

    private void OnWindowOpened(object? sender, EventArgs e)
    {
        VideoView.MediaPlayer = mediaPlayer;
                
    }

    public void PlayVideo(string url)
    {
        var media = new Media(
            libVLC,
            url,
            FromType.FromLocation);

        mediaPlayer.Play(media);
    }
}