using UnityEngine;
using UnityEngine.UI;

public class ProfileScrollBar : MonoBehaviour
{
    public float fixedSize = 1f; // Set your desired constant handle size here

    private Scrollbar scrollbar;

    private void Awake()
    {
        scrollbar = GetComponent<Scrollbar>();
    }

    private void OnEnable()
    {
        Canvas.willRenderCanvases += OnWillRenderCanvases;
    }

    private void OnDisable()
    {
        Canvas.willRenderCanvases -= OnWillRenderCanvases;
    }

    private void OnWillRenderCanvases()
    {
        if (scrollbar != null)
        {
            scrollbar.size = fixedSize;
        }
    }
}
