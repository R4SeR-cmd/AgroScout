import { useEffect, useMemo } from "react";

type Props = {
  open: boolean;
  lat: number;
  lng: number;
  description: string;
  imageUrl: string;
  imageFile: File | null;
  onDescriptionChange: (v: string) => void;
  onImageUrlChange: (v: string) => void;
  onImageFileChange: (f: File | null) => void;
  onClose: () => void;
  onSubmit: () => void;
  busy: boolean;
};

export function PostCreateModal({
  open,
  lat,
  lng,
  description,
  imageUrl,
  imageFile,
  onDescriptionChange,
  onImageUrlChange,
  onImageFileChange,
  onClose,
  onSubmit,
  busy,
}: Props) {
  const preview = useMemo(() => (imageFile ? URL.createObjectURL(imageFile) : null), [imageFile]);

  useEffect(() => {
    return () => {
      if (preview) URL.revokeObjectURL(preview);
    };
  }, [preview]);

  if (!open) return null;

  return (
    <div
      className="modal-backdrop"
      role="dialog"
      aria-modal="true"
      onMouseDown={(e) => e.target === e.currentTarget && onClose()}
    >
      <div className="modal modal--post" onMouseDown={(e) => e.stopPropagation()}>
        <div className="modal__head">
          <p className="modal__kicker">Новий звіт</p>
          <h2>Фото з поля</h2>
        </div>
        <p className="modal__hint">
          Координати: <code className="modal__code">{lat.toFixed(6)}</code>,{" "}
          <code className="modal__code">{lng.toFixed(6)}</code>
        </p>
        <label htmlFor="post-desc">Опис проблеми</label>
        <textarea id="post-desc" value={description} onChange={(e) => onDescriptionChange(e.target.value)} />
        <label htmlFor="post-file">Фото з поля (обов’язково)</label>
        <input
          id="post-file"
          type="file"
          accept="image/jpeg,image/png,image/webp,image/gif"
          className="modal__file"
          onChange={(e) => {
            const f = e.target.files?.[0] ?? null;
            onImageFileChange(f);
          }}
        />
        <label htmlFor="post-img">Або URL зображення</label>
        <input
          id="post-img"
          type="text"
          value={imageUrl}
          onChange={(e) => onImageUrlChange(e.target.value)}
          placeholder="https://… або залиште порожнім після завантаження файлу"
        />
        {preview ? <img className="modal__preview" src={preview} alt="Попередній перегляд" /> : null}
        <div className="modal__actions">
          <button type="button" className="btn btn--ghost" disabled={busy} onClick={onClose}>
            Скасувати
          </button>
          <button type="button" className="btn btn--primary" disabled={busy} onClick={onSubmit}>
            {busy ? "…" : "Створити"}
          </button>
        </div>
      </div>
    </div>
  );
}
