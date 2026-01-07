using System;
using System.Collections.Concurrent;
using System.IO;
using DefaultNamespace;
using UnityEngine;

public class App : MonoBehaviour
{
    private GameConfig _config;
    private FileSystemWatcher _watcher;

    private static App _instance;

    public GameConfig Config => _config;

    public static App Instance => _instance;
    
    ConcurrentQueue<string> _fileChangedEventsQueue = new();

    private void Awake()
    {
        _instance = this;

        string configPath = Path.Combine(Application.streamingAssetsPath, "config.json");
        string configJson = File.ReadAllText(configPath);
        _config = JsonUtility.FromJson<GameConfig>(configJson);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _watcher = new FileSystemWatcher(_config.itemSizeFolder);
        _watcher.Created += OnFileCreated;
        _watcher.Changed += OnFileCreated;
        _watcher.EnableRaisingEvents = true;

        Debug.Log("Überwache Ordner: " + _config.itemSizeFolder);
    }

    private void OnFileCreated(object sender, FileSystemEventArgs e)
    {
        _fileChangedEventsQueue.Enqueue(e.FullPath);
        
       
    }

    // Update is called once per frame
    void Update()
    {
        while (_fileChangedEventsQueue.TryDequeue(out var path))
        {
            HandleFileChangedEvent(path);
        }
    }

    private void HandleFileChangedEvent(string filePath)
    {
        if (filePath.EndsWith("dims.txt"))
        {
            var dimsText = File.ReadAllText(filePath);
            var dims = dimsText.Split(";");

            var itemSize = new Vector3(float.Parse(dims[0]), float.Parse(dims[1]), float.Parse(dims[2]));
            Debug.Log($"Item size: {itemSize}");

            BoxCreator.Instance.ItemSize = itemSize;
        }
    }
}