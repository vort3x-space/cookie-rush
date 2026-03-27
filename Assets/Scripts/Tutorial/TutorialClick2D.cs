using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TutorialClick2D : BaseTutorial
{
    [SerializeField] protected Image _hand;
    [SerializeField] protected bool isScaleAnimation;
    [SerializeField] protected bool isMoveAnimation;
    [SerializeField] protected float moveDuration = 2f;
    [SerializeField] protected float moveWaitDuration = 0.25f;
    [SerializeField] protected Transform startObject;
    [SerializeField] protected Transform endObject;
    [SerializeField] protected bool finishTutorial;
    [SerializeField] protected bool isActivated = false;
    private Vector2 StartPos => !startObject.TryGetComponent(out RectTransform rt) && Camera.main
        ? Camera.main.WorldToScreenPoint(startObject.transform.position)
        : startObject.transform.position;

    private Vector2 EndPos => !endObject.TryGetComponent(out RectTransform rt) && Camera.main
        ? Camera.main.WorldToScreenPoint(endObject.transform.position)
        : endObject.transform.position;


    protected override bool TutorialNotStartCondition()
    {
        return false;
    }

    protected override bool TutorialStartCondition()
    {
        return true;
    }

    protected override bool TutorialEndCondition()
    {
        return finishTutorial;
    }

    protected override void OnTutorialStart()
    {
        if (!_hand.gameObject.activeInHierarchy) _hand.gameObject.SetActive(true);

        if (isScaleAnimation)
        {
            ScaleAnimation();
        }

        if (isMoveAnimation)
            StartCoroutine(MoveAnimation(ActivateTutorial));
        else
        {
            var startPos = StartPos;
            _hand.transform.position = startPos;
            ActivateTutorial();
        }
    }

    private void ActivateTutorial()
    {
        isActivated = true;
    }

    protected override void OnTutorialEnd()
    {

    }


    protected virtual void Awake()
    {

        _hand.gameObject.SetActive(false);
        var startPos = StartPos;
        _hand.transform.position = startPos;
    }

    protected virtual void Update()
    {
        if (!isActivated) return;

        if (Input.GetMouseButtonDown(0))
        {
            finishTutorial = true;
        }
    }

    private IEnumerator MoveAnimation(Action onMoveEndPosition = null)
    {
        var startPos = StartPos;
        var endPos = EndPos;
        _hand.transform.position = startPos;
        yield return new WaitForSecondsRealtime(moveWaitDuration);
        var startDif = endPos - startPos;

        while (!finishTutorial)
        {
            Vector2 handPos = _hand.rectTransform.position;
            var currentDifF = endPos - handPos;
            if (currentDifF.magnitude < 0.1f)
            {
                onMoveEndPosition?.Invoke();
                yield return new WaitForSecondsRealtime(moveWaitDuration);
                _hand.rectTransform.position = startPos;
                yield return new WaitForSecondsRealtime(moveWaitDuration);
            }
            var translateAmount = startDif / moveDuration * Time.unscaledDeltaTime;
            if (currentDifF.magnitude < translateAmount.magnitude)
                translateAmount = currentDifF;
            _hand.rectTransform.Translate(translateAmount);
            yield return null;
        }

    }

    private void ScaleAnimation()
    {
        var seq = DOTween.Sequence();
        seq.Append(_hand.transform.DOScale(1.5f, 0.5f));
        seq.Append(_hand.transform.DOScale(1f, 0.5f));
        seq.SetLoops(-1);
        seq.SetUpdate(true);
        seq.SetLink(_hand.gameObject);
    }
}
