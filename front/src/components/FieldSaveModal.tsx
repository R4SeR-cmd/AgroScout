type Props = {
  open: boolean;
  vertexCount: number;
  name: string;
  onNameChange: (v: string) => void;
  onClose: () => void;
  onSubmit: () => void;
  busy: boolean;
};

export function FieldSaveModal({ open, vertexCount, name, onNameChange, onClose, onSubmit, busy }: Props) {
  if (!open) return null;

  return (
    <div className="modal-backdrop" role="dialog" aria-modal="true" onMouseDown={(e) => e.target === e.currentTarget && onClose()}>
      <div className="modal modal--field" onMouseDown={(e) => e.stopPropagation()}>
        <div className="modal__head">
          <p className="modal__kicker">Полігон</p>
          <h2>Зберегти поле</h2>
        </div>
        <p className="modal__hint">
          Вершин: {vertexCount}. Полігон буде автоматично замкнено при відправці ([lon, lat] на бекенд).
        </p>
        <label htmlFor="field-name">Назва поля</label>
        <input id="field-name" type="text" value={name} onChange={(e) => onNameChange(e.target.value)} />
        <div className="modal__actions">
          <button type="button" className="btn btn--ghost" disabled={busy} onClick={onClose}>
            Назад
          </button>
          <button type="button" className="btn btn--accent" disabled={busy} onClick={onSubmit}>
            {busy ? "…" : "Зберегти"}
          </button>
        </div>
      </div>
    </div>
  );
}
