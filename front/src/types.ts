export type ApiConfig = {
  userApi: string;
  postApi: string;
  geoApi: string;
};

/** Режим відображення маркерів постів на карті. */
export type PostViewMode = "all" | "near" | "field";

export type PostDto = {
  id: string;
  userId: string;
  description: string;
  imageUrl: string;
  latitude: number;
  longitude: number;
  createdAt: string;
  isVerified: boolean;
  trustScore: number;
  expertConfirmationCount: number;
};

export type CommentDto = {
  id: string;
  postId: string;
  userId: string;
  text: string;
  createdAt: string;
  isAiGenerated: boolean;
  /** З Post.API (User.API public-batch); можуть бути порожні для старих даних. */
  authorFirstName?: string | null;
  authorLastName?: string | null;
  authorRole?: string | null;
};

export type FieldDto = {
  id: string;
  name: string;
  /** Backend: [[lon, lat], ...] closed ring */
  coordinates: number[][];
};
