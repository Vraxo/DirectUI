using System.Numerics;
using DirectUI;
using DirectUI.Core;
using Sonorize.Playback;

namespace Sonorize.Library;

public class LibraryView
{
    private readonly MusicLibrary _musicLibrary;
    private readonly PlaybackManager _playbackManager;
    private readonly Settings _settings;
    public Action<int>? OnSongRightClicked { get; set; }

    private int _selectedTrackIndex = -1;
    private readonly DataGridColumn[] _columns;
    private IReadOnlyList<MusicFile> _currentViewFiles = new List<MusicFile>();

    public IReadOnlyList<MusicFile> GetCurrentViewFiles() => _currentViewFiles;

    public LibraryView(MusicLibrary musicLibrary, PlaybackManager playbackManager, Settings settings, Action<int>? onSongRightClicked)
    {
        _musicLibrary = musicLibrary;
        _playbackManager = playbackManager;
        _settings = settings;
        OnSongRightClicked = onSongRightClicked;

        _columns =
        [
            new DataGridColumn("Title", 350, nameof(MusicFile.Title)),
            new DataGridColumn("Artist", 250, nameof(MusicFile.Artist)),
            new DataGridColumn("Album", 250, nameof(MusicFile.Album)),
            new DataGridColumn("Duration", 100, nameof(MusicFile.Duration)),
        ];
    }

    public void Draw(UIContext context, Vector2 position, Vector2 size, int activeSidebarIndex, Settings settings, string? searchText)
    {
        if (activeSidebarIndex == 0)
        {
            _currentViewFiles = _musicLibrary.Files;
        }
        else
        {
            int playlistIndex = activeSidebarIndex - 1;
            if (playlistIndex >= 0 && playlistIndex < settings.Playlists.Count)
            {
                _currentViewFiles = settings.Playlists[playlistIndex].Tracks;
            }
            else
            {
                _currentViewFiles = new List<MusicFile>();
            }
        }

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            _currentViewFiles = _currentViewFiles.Where(f =>
                f.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                f.Artist.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                f.Album.Contains(searchText, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        _playbackManager.SetTracklist(_currentViewFiles);

        int previousSelectedTrackIndex = _selectedTrackIndex;
        bool rowDoubleClicked = false;

        if (size.X > 0 && size.Y > 0)
        {
            UI.DataGrid<MusicFile>(
                "musicGrid",
                _currentViewFiles,
                _columns,
                ref _selectedTrackIndex,
                size,
                out rowDoubleClicked,
                position,
                autoSizeColumns: true,
                trimCellText: settings.TrackListOverflow == TextOverflowMode.Truncate,
                rowVerticalPadding: settings.CompactnessLevel,
                enableZebraStriping: settings.EnableZebraStriping,
                onRowRightClick: OnSongRightClicked
            );
        }

        bool selectionChanged = _selectedTrackIndex != previousSelectedTrackIndex;

        if (_settings.PlayOnDoubleClick)
        {
            if (rowDoubleClicked)
            {
                _playbackManager.Play(_selectedTrackIndex);
            }
        }
        else
        {
            if (selectionChanged)
            {
                _playbackManager.Play(_selectedTrackIndex);
            }
        }

        if (_selectedTrackIndex != _playbackManager.CurrentTrackIndex)
        {
            _selectedTrackIndex = _playbackManager.CurrentTrackIndex;
        }
    }
}