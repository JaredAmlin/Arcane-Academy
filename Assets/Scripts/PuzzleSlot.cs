using UnityEngine;
using UnityEngine.EventSystems;

public class PuzzleSlot : MonoBehaviour, IDropHandler
{
    [SerializeField] private int _id;

    private void Start()
    {
        PuzzleManager.onRoundComplete += PuzzleManager_onRoundComplete;
    }

    private void OnDisable()
    {
        PuzzleManager.onRoundComplete -= PuzzleManager_onRoundComplete;
    }

    public void OnDrop(PointerEventData eventData)
    {
        DragItem item = eventData.pointerDrag.gameObject.GetComponent<DragItem>();

        int id = item.ID();

        if (id == _id)
        {
            eventData.pointerDrag.transform.position = transform.position;
            item.Match();
        }
        else
        {
            eventData.pointerDrag.transform.position = transform.position;
        }
    }

    private void PuzzleManager_onRoundComplete()
    {
        Destroy(this.gameObject);
    }

    public void SetID(int id)
    {
        _id = id;
    }
}
