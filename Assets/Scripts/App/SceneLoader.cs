using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : Singleton<SceneLoader>
{
    // TODO: add transition animation
    // [SerializeField] private Animator transitionAnimator;
    // private const float transitionDuration = 1f;
    // private const float loadBufferDuration = 0.1f;

    // TODO: temporarily values while animation is not implemented
    private const float transitionDuration = 0.1f;
    private const float loadBufferDuration = 0.1f;
    private static int _totalScenes;
    private SceneIndex _currentSceneIndex = SceneIndex.Persistent;

    public override void Awake()
    {
        base.Awake();

        _totalScenes = SceneManager.sceneCountInBuildSettings;
    }

    public Coroutine LoadScene(SceneIndex sceneIndex)
    {
        if ((int)sceneIndex < 0 || (int)sceneIndex >= _totalScenes)
        {
            Debug.LogWarning($"Scene index {sceneIndex} is out of bounds. Total scenes: {_totalScenes}");
            return null;
        }

        return StartCoroutine(LoadSceneAnimation(sceneIndex));
    }

    private IEnumerator LoadSceneAnimation(SceneIndex sceneIndex)
    {
        // transitionAnimator.SetTrigger("Start");
        yield return new WaitForSeconds(transitionDuration);

        yield return new WaitForSeconds(loadBufferDuration);
        
        if (_currentSceneIndex != SceneIndex.Persistent)
        {
            SceneManager.UnloadSceneAsync((int)_currentSceneIndex);
        }
    
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync((int)sceneIndex, LoadSceneMode.Additive);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        Scene loadedScene = SceneManager.GetSceneByBuildIndex((int)sceneIndex);
        if (loadedScene.IsValid())
        {
            _currentSceneIndex = sceneIndex;
            SceneManager.SetActiveScene(loadedScene);
        }

        yield return new WaitForSeconds(loadBufferDuration);

        // transitionAnimator.SetTrigger("End");
        yield return new WaitForSeconds(transitionDuration);
    }

    public SceneIndex GetCurrentSceneIndex()
    {
        return (SceneIndex)SceneManager.GetActiveScene().buildIndex;
    }
}

// every scene in the build must be added here
public enum SceneIndex
{
    Persistent = 0,
    Title = 1,
    LevelSelect = 2,
    Gameplay = 3,
}
