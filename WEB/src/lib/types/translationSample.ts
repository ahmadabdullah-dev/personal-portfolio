export interface AddTranslationSampleDto {
  translationId: string;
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
