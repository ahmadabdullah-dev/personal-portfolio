export interface AddTranslationSampleDto {
  title: string;
  slug?: string | null;
  summary?: string | null;
  client?: string | null;
  isClientConfidential: boolean;
  industry?: string | null;
  contentType?: string | null;
  completedOn?: string | null; // "YYYY-MM-DD"
  clientTestimonial?: string | null;
  sourceText?: string | null;
  translatedText?: string | null;
  sourceWordCount?: number | null;
  challenges?: string | null;
  approach?: string | null;
  document?: File | null;
  image?: File | null;
  isFeatured: boolean;
  isPublished: boolean;
  displayOrder: number;
}
export interface TranslationSampleDto {
  id: string;
  title: string;
  slug?: string | null;
  summary?: string | null;
  client?: string | null;
  isClientConfidential: boolean;
  industry?: string | null;
  contentType?: string | null;
  completedOn?: string | null;
  clientTestimonial?: string | null;
  sourceText?: string | null;
  translatedText?: string | null;
  sourceWordCount?: number | null;
  challenges?: string | null;
  approach?: string | null;
  documentUrl?: string | null;
  imageUrl?: string | null;
  isFeatured: boolean;
  isPublished: boolean;
  displayOrder: number;
  document?: File | null;
  image?: File | null;
}
export interface UpdateTranslationSampleDto {
  id: string;
  title?: string | null;
  slug?: string | null;
  summary?: string | null;
  client?: string | null;
  isClientConfidential: boolean;
  industry?: string | null;
  contentType?: string | null;
  completedOn?: string | null; 
  clientTestimonial?: string | null;
  sourceText?: string | null;
  translatedText?: string | null;
  sourceWordCount?: number | null;
  challenges?: string | null;
  approach?: string | null;
  documentUrl?: string | null;
  imageUrl?: string | null;
  isFeatured: boolean;
  isPublished: boolean;
  displayOrder: number;
  document?: File | null;
  image?: File | null;
}