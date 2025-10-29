using System;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;

public class NoiseManager : MonoBehaviour
{
    public RawImage noiseTextureImage;
    public Terrain noiseTerrain;

    public int width = 256;
    public int height = 256;

    private string[] _noiseTypes;
    private int _currentNoiseIndex, _lastNoiseIndex;
    private Noise _noise;
    private float _scale, lastScale;
    private int _seed, lastSeed;
    private int _height, lastHeight;
    private int _width, lastWidth;
    private int _depth, lastDepth;
    private int _octaves, lastOctaves;
    private int _randomOffsetX, lastRandomOffsetX;
    private int _randomOffsetY, lastRandomOffsetY;

    void Awake()
    {
        _noiseTypes = Noise.noiseTypes.Keys.ToArray();

        _scale = 0.1f;
        _seed = 0;
        _height = 0;
        _width = 256;
        _depth = 256;
        _octaves = 1;
        _randomOffsetX = 0;
        _randomOffsetY = 0;
        _noise = new PerlinNoise();
        recomputeNoise();
    }

    private void recomputeNoise()
    {
        System.Type NoiseClass = Noise.noiseTypes[_noiseTypes[_currentNoiseIndex]];
        _noise = (Noise) Activator.CreateInstance(NoiseClass);
        _noise.seed = _seed;
        float[,] noise = new float[width, height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                noise[y, x] = _noise.GenerateNoise(x, y, _scale);
                for(int o = 1; o < _octaves; o++)
                {
                    float frequency = Mathf.Pow(2, o);
                    float amplitude = Mathf.Pow(0.5f, o);
                    noise[y, x] += _noise.GenerateNoise(
                        x * frequency + _randomOffsetX,
                        y * frequency + _randomOffsetY, _scale
                        ) * amplitude;
                }
            }
        }
        //Heightmap adjustment
        setNoiseTexture(noise);
    }

    private void setNoiseTexture(float[,] noise)
    {
        Color[] pixels = new Color[width * height];
        for(int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                pixels[x + width * y ] = Color.Lerp(Color.black, Color.white, noise[y, x]);//Map noise value to color
            }
        }

        Texture2D TEXTURE = new Texture2D(width, height);
        TEXTURE.SetPixels(pixels);
        TEXTURE.Apply();
        noiseTextureImage.texture = TEXTURE;
        noiseTerrain.terrainData.SetHeights(0, 0, noise);
    }

    private void UpdateGUI()
    {
        if (_scale == lastScale && _seed == lastSeed && _currentNoiseIndex == _lastNoiseIndex && lastHeight == _height && lastWidth == _width && lastOctaves == _octaves && lastRandomOffsetX == _randomOffsetX && lastRandomOffsetY == _randomOffsetY)
            return;

        recomputeNoise();

        lastScale = _scale;
        lastSeed = _seed;
        _lastNoiseIndex = _currentNoiseIndex;
        lastHeight = _height;
        lastWidth = _width;
        lastDepth = _depth;
        lastOctaves = _octaves;
        lastRandomOffsetX = _randomOffsetX; 
        lastRandomOffsetY = _randomOffsetY;
    }
    private void OnGUI()
    {
        _currentNoiseIndex = GUI.SelectionGrid(new Rect(0,0, 100, _noiseTypes.Length * 25),
            _currentNoiseIndex, 
            _noiseTypes,
            1
            );




        _scale = GUI.HorizontalSlider(new Rect(120, 0, 100, 20), _scale, 0.01f, 0.3f);
        _seed = (int) GUI.HorizontalSlider(new Rect(120, 30, 100, 20), _seed, 0, 100);



        //Height, Width, Depth sliders
        _height = (int) GUI.HorizontalSlider(new Rect(120, 60, 100, 20), _height, 0, 100);
        _width = (int) GUI.HorizontalSlider(new Rect(120, 90, 100, 20), _width, 0, 256);
        _depth = (int) GUI.HorizontalSlider(new Rect(120, 120, 100, 20), _depth, 0, 256);
        // Apply changes to terrain size
        noiseTerrain.terrainData.size = new Vector3(noiseTerrain.terrainData.size.x, _height, noiseTerrain.terrainData.size.z);
        noiseTerrain.terrainData.size = new Vector3(_width, noiseTerrain.terrainData.size.y, noiseTerrain.terrainData.size.z);
        noiseTerrain.terrainData.size = new Vector3(noiseTerrain.terrainData.size.x, noiseTerrain.terrainData.size.y, _depth);




        _octaves = (int) GUI.HorizontalSlider(new Rect(120, 150, 100, 20), _octaves, 1, 8);

        _randomOffsetX = (int) GUI.HorizontalSlider(new Rect(120, 180, 100, 20), _randomOffsetX, 0, 100);
        _randomOffsetY = (int) GUI.HorizontalSlider(new Rect(120, 210, 100, 20), _randomOffsetY, 0, 100);



        GUI.Label(new Rect(230, 0, 100, 20), "Scale: " + _scale.ToString("F2"));

        GUI.Label(new Rect(230, 30, 100, 20), "Seed: " + _seed);

        GUI.Label(new Rect(230, 60, 100, 20), "Height: " + _height);

        GUI.Label(new Rect(230, 90, 100, 20), "Width: " + _width);

        GUI.Label(new Rect(230, 120, 100, 20), "Depth: " + _depth);

        GUI.Label(new Rect(230, 150, 100, 20), "Octaves: " + _octaves);

        GUI.Label(new Rect(230, 180, 100, 20), "X Offset: " + _randomOffsetX);
        
        GUI.Label(new Rect(230, 210, 100, 20), "Y Offset: " + _randomOffsetY);

        if (GUI.changed)
        {
            UpdateGUI();
        }

    }
}
