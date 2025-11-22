using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField]
    private List<GameObject> randomLevels = new List<GameObject>();
    [SerializeField]
    private List<GameObject> levelQueue = new List<GameObject>();

    [SerializeField]
    private List<GameObject> activeLevels = new List<GameObject>();
    
    [SerializeField]
    private GameObject player;

    [SerializeField]
    private int sectionsSpawned = 0;

    [SerializeField]
    private int despawnRange = 0;

    [SerializeField]
    private float distance = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        SpawnSection();
        SpawnSection();
        SpawnSection();
        SpawnSection();
        SpawnSection();
        SpawnSection();

    }
    private void SpawnSection()
    {

        if (levelQueue.Count == 0) 
        { levelQueue.Add(randomLevels[UnityEngine.Random.Range(0, randomLevels.Count)]); }
        sectionsSpawned++;
        GameObject newSection = Instantiate(Instance.levelQueue[0]);
        levelQueue.RemoveAt(0);
        activeLevels.Add(newSection);
        Vector3 spawnPosition = new Vector3(0, 0, sectionsSpawned * 22); // Assuming each section is 50 units long
        newSection.transform.position = spawnPosition;
        newSection.transform.SetParent(transform);
    }
    private void Update()
    {
        // Calculate the distance between the player and the first level object
        distance = player.transform.position.z - activeLevels[0].transform.position.z;

        // Check if the distance exceeds the despawn range
        if (distance > despawnRange)
        {
            Destroy(activeLevels[0]);
            activeLevels.RemoveAt(0);
            SpawnSection();
        }
    }
}
