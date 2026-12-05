import { useEffect, useMemo } from "react";
import { useNavigate, useParams } from "react-router";
import { Controller, useForm, useWatch } from "react-hook-form";
import {
  Alert,
  Box,
  Button,
  CircularProgress,
  Container,
  FormControlLabel,
  Link,
  Paper,
  Stack,
  Switch,
  TextField,
  Typography,
} from "@mui/material";
import {
  useGetTranslationSampleBySlug,
  useUpdateTranslationSample,
} from "../../lib/hooks/useTranslation";

const MAX_IMAGE_SIZE = 5 * 1024 * 1024;
const MAX_DOCUMENT_SIZE = 10 * 1024 * 1024;
const ALLOWED_IMAGE_TYPES = ["image/jpeg", "image/png", "image/webp"];
const ALLOWED_DOCUMENT_TYPES = [
  "application/pdf",
  "application/msword",
  "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
];
const SLUG_PATTERN = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;

type FormValues = {
  title: string;
  slug: string;
  summary: string;
  client: string;
  isClientConfidential: boolean;
  industry: string;
  contentType: string;
  completedOn: string; // "YYYY-MM-DD"
  clientTestimonial: string;
  sourceText: string;
  translatedText: string;
  sourceWordCount: number | null;
  challenges: string;
  approach: string;
  isFeatured: boolean;
  isPublished: boolean;
  displayOrder: number;
  document: File | null; // only set when a new document is picked
  image: File | null; // only set when a new image is picked
};

const emptyToUndefined = (value?: string | null) => {
  const trimmed = value?.trim();
  return trimmed ? trimmed : undefined;
};

export default function UpdateTranslationSample() {
  const { slug = "" } = useParams<{ slug: string }>();
  const navigate = useNavigate();
  const { data: sample, isLoading } = useGetTranslationSampleBySlug(slug);
  const update = useUpdateTranslationSample();

  const { control, handleSubmit } = useForm<FormValues>({
    values: sample && {
      title: sample.title ?? "",
      slug: sample.slug ?? "",
      summary: sample.summary ?? "",
      client: sample.client ?? "",
      isClientConfidential: sample.isClientConfidential,
      industry: sample.industry ?? "",
      contentType: sample.contentType ?? "",
      completedOn: sample.completedOn ?? "",
      clientTestimonial: sample.clientTestimonial ?? "",
      sourceText: sample.sourceText ?? "",
      translatedText: sample.translatedText ?? "",
      sourceWordCount: sample.sourceWordCount ?? null,
      challenges: sample.challenges ?? "",
      approach: sample.approach ?? "",
      isFeatured: sample.isFeatured,
      isPublished: sample.isPublished,
      displayOrder: sample.displayOrder,
      document: null,
      image: null,
    },
    resetOptions: { keepDirtyValues: true },
  });

  const image = useWatch({ control, name: "image" });
  const document = useWatch({ control, name: "document" });

  const preview = useMemo(
    () => (image ? URL.createObjectURL(image) : null),
    [image],
  );

  useEffect(() => {
    return () => {
      if (preview) URL.revokeObjectURL(preview);
    };
  }, [preview]);

  const onSubmit = (values: FormValues) => {
    if (!sample?.id) return;

    update.mutate(
      {
        id: sample.id,
        title: values.title.trim(),
        slug: emptyToUndefined(values.slug),
        summary: emptyToUndefined(values.summary),
        client: emptyToUndefined(values.client),
        isClientConfidential: values.isClientConfidential,
        industry: emptyToUndefined(values.industry),
        contentType: emptyToUndefined(values.contentType),
        completedOn: emptyToUndefined(values.completedOn),
        clientTestimonial: emptyToUndefined(values.clientTestimonial),
        sourceText: emptyToUndefined(values.sourceText),
        translatedText: emptyToUndefined(values.translatedText),
        sourceWordCount: values.sourceWordCount ?? undefined,
        challenges: emptyToUndefined(values.challenges),
        approach: emptyToUndefined(values.approach),
        isFeatured: values.isFeatured,
        isPublished: values.isPublished,
        displayOrder: values.displayOrder,
        document: values.document ?? undefined,
        image: values.image ?? undefined,
      },
      {
        onSuccess: (updated) =>
          navigate(
            `/samples/${encodeURIComponent(updated?.slug ?? sample.slug ?? slug)}`,
          ),
      },
    );
  };

  if (isLoading) {
    return (
      <Box sx={{ display: "flex", justifyContent: "center", mt: 8 }}>
        <CircularProgress />
      </Box>
    );
  }

  if (!sample) {
    return (
      <Container maxWidth="sm" sx={{ py: 8 }}>
        <Alert severity="info" variant="outlined">
          This translation sample doesn't exist or was removed.
        </Alert>
      </Container>
    );
  }

  return (
    <Container maxWidth="md" sx={{ py: 8 }}>
      <Typography variant="h3" sx={{ mb: 4 }}>
        Update translation sample
      </Typography>

      <Paper
        component="form"
        noValidate
        onSubmit={handleSubmit(onSubmit)}
        sx={{ p: 4, border: 1, borderColor: "divider" }}
      >
        <Stack spacing={3}>
          {update.isError && (
            <Alert severity="error" onClose={() => update.reset()}>
              {update.error.message}
            </Alert>
          )}

          <Controller
            name="title"
            control={control}
            rules={{
              required: "Title is required",
              maxLength: { value: 250, message: "Use 250 characters or fewer" },
            }}
            render={({ field, fieldState }) => (
              <TextField
                {...field}
                label="Title"
                fullWidth
                error={!!fieldState.error}
                helperText={fieldState.error?.message}
              />
            )}
          />

          <Controller
            name="slug"
            control={control}
            rules={{
              maxLength: { value: 250, message: "Use 250 characters or fewer" },
              pattern: {
                value: SLUG_PATTERN,
                message: "Lowercase letters, numbers and hyphens only",
              },
            }}
            render={({ field, fieldState }) => (
              <TextField
                {...field}
                label="Slug"
                fullWidth
                error={!!fieldState.error}
                helperText={
                  fieldState.error?.message ??
                  "Optional. e.g. medical-device-manual"
                }
              />
            )}
          />

          <Controller
            name="summary"
            control={control}
            render={({ field, fieldState }) => (
              <TextField
                {...field}
                label="Summary"
                fullWidth
                multiline
                minRows={3}
                error={!!fieldState.error}
                helperText={fieldState.error?.message}
              />
            )}
          />

          <Stack direction={{ xs: "column", sm: "row" }} spacing={3}>
            <Controller
              name="client"
              control={control}
              rules={{
                maxLength: {
                  value: 250,
                  message: "Use 250 characters or fewer",
                },
              }}
              render={({ field, fieldState }) => (
                <TextField
                  {...field}
                  label="Client"
                  fullWidth
                  error={!!fieldState.error}
                  helperText={fieldState.error?.message}
                />
              )}
            />

            <Controller
              name="completedOn"
              control={control}
              render={({ field, fieldState }) => (
                <TextField
                  {...field}
                  label="Completed on"
                  type="date"
                  fullWidth
                  slotProps={{ inputLabel: { shrink: true } }}
                  error={!!fieldState.error}
                  helperText={fieldState.error?.message}
                />
              )}
            />
          </Stack>

          <Controller
            name="isClientConfidential"
            control={control}
            render={({ field }) => (
              <FormControlLabel
                label="Client is confidential"
                control={
                  <Switch
                    checked={!!field.value}
                    onChange={(_, checked) => field.onChange(checked)}
                  />
                }
              />
            )}
          />

          <Stack direction={{ xs: "column", sm: "row" }} spacing={3}>
            <Controller
              name="industry"
              control={control}
              rules={{
                maxLength: {
                  value: 100,
                  message: "Use 100 characters or fewer",
                },
              }}
              render={({ field, fieldState }) => (
                <TextField
                  {...field}
                  label="Industry"
                  fullWidth
                  error={!!fieldState.error}
                  helperText={fieldState.error?.message ?? "e.g. Medical"}
                />
              )}
            />

            <Controller
              name="contentType"
              control={control}
              rules={{
                maxLength: {
                  value: 100,
                  message: "Use 100 characters or fewer",
                },
              }}
              render={({ field, fieldState }) => (
                <TextField
                  {...field}
                  label="Content type"
                  fullWidth
                  error={!!fieldState.error}
                  helperText={fieldState.error?.message ?? "e.g. User manual"}
                />
              )}
            />
          </Stack>

          <Controller
            name="sourceWordCount"
            control={control}
            rules={{
              min: { value: 0, message: "Word count cannot be negative" },
              validate: (v) =>
                v == null ||
                Number.isInteger(v) ||
                "Word count must be a whole number",
            }}
            render={({ field, fieldState }) => (
              <TextField
                {...field}
                value={field.value ?? ""}
                onChange={(e) =>
                  field.onChange(
                    e.target.value === "" ? null : Number(e.target.value),
                  )
                }
                label="Source word count"
                type="number"
                fullWidth
                slotProps={{ htmlInput: { min: 0, step: 1 } }}
                error={!!fieldState.error}
                helperText={fieldState.error?.message}
              />
            )}
          />

          <Controller
            name="sourceText"
            control={control}
            render={({ field, fieldState }) => (
              <TextField
                {...field}
                label="Source text"
                fullWidth
                multiline
                minRows={5}
                error={!!fieldState.error}
                helperText={fieldState.error?.message}
              />
            )}
          />

          <Controller
            name="translatedText"
            control={control}
            render={({ field, fieldState }) => (
              <TextField
                {...field}
                label="Translated text"
                fullWidth
                multiline
                minRows={5}
                error={!!fieldState.error}
                helperText={fieldState.error?.message}
              />
            )}
          />

          <Controller
            name="challenges"
            control={control}
            render={({ field, fieldState }) => (
              <TextField
                {...field}
                label="Challenges"
                fullWidth
                multiline
                minRows={3}
                error={!!fieldState.error}
                helperText={fieldState.error?.message}
              />
            )}
          />

          <Controller
            name="approach"
            control={control}
            render={({ field, fieldState }) => (
              <TextField
                {...field}
                label="Approach"
                fullWidth
                multiline
                minRows={3}
                error={!!fieldState.error}
                helperText={fieldState.error?.message}
              />
            )}
          />

          <Controller
            name="clientTestimonial"
            control={control}
            render={({ field, fieldState }) => (
              <TextField
                {...field}
                label="Client testimonial"
                fullWidth
                multiline
                minRows={3}
                error={!!fieldState.error}
                helperText={fieldState.error?.message}
              />
            )}
          />

          <Controller
            name="displayOrder"
            control={control}
            rules={{
              validate: (v) =>
                Number.isInteger(v) || "Display order must be a whole number",
            }}
            render={({ field, fieldState }) => (
              <TextField
                {...field}
                onChange={(e) =>
                  field.onChange(
                    e.target.value === "" ? 0 : Number(e.target.value),
                  )
                }
                label="Display order"
                type="number"
                fullWidth
                error={!!fieldState.error}
                helperText={fieldState.error?.message}
              />
            )}
          />

          <Stack direction="row" spacing={4}>
            <Controller
              name="isPublished"
              control={control}
              render={({ field }) => (
                <FormControlLabel
                  label="Published"
                  control={
                    <Switch
                      checked={!!field.value}
                      onChange={(_, checked) => field.onChange(checked)}
                    />
                  }
                />
              )}
            />

            <Controller
              name="isFeatured"
              control={control}
              render={({ field }) => (
                <FormControlLabel
                  label="Featured"
                  control={
                    <Switch
                      checked={!!field.value}
                      onChange={(_, checked) => field.onChange(checked)}
                    />
                  }
                />
              )}
            />
          </Stack>

          {/* Image */}
          <Controller
            name="image"
            control={control}
            rules={{
              validate: (file) => {
                if (!file) return true;
                if (!ALLOWED_IMAGE_TYPES.includes(file.type))
                  return "Use a JPG, PNG or WEBP image";
                if (file.size > MAX_IMAGE_SIZE)
                  return "Image must be 5 MB or smaller";
                return true;
              },
            }}
            render={({ field: { onChange }, fieldState }) => (
              <Box>
                {(sample.imageUrl || preview) && (
                  <Stack direction="row" spacing={2} sx={{ mb: 2 }}>
                    {[
                      { label: "Current image", src: sample.imageUrl },
                      { label: "New image", src: preview },
                    ]
                      .filter((img) => img.src)
                      .map((img) => (
                        <Box key={img.label} sx={{ flex: 1, minWidth: 0 }}>
                          <Typography variant="caption" color="text.secondary">
                            {img.label}
                          </Typography>
                          <Box
                            component="img"
                            src={img.src!}
                            alt={img.label}
                            sx={{
                              display: "block",
                              width: "100%",
                              aspectRatio: "16 / 9",
                              objectFit: "cover",
                              mt: 1,
                              border: 1,
                              borderColor: "divider",
                            }}
                          />
                        </Box>
                      ))}
                  </Stack>
                )}

                <Stack direction="row" spacing={2}>
                  <Button component="label" variant="outlined" color="inherit">
                    {sample.imageUrl || preview
                      ? "Change image"
                      : "Choose image"}
                    <input
                      hidden
                      type="file"
                      accept={ALLOWED_IMAGE_TYPES.join(",")}
                      onChange={(e) => {
                        onChange(e.target.files?.[0] ?? null);
                        e.target.value = "";
                      }}
                    />
                  </Button>

                  {preview && (
                    <Button color="inherit" onClick={() => onChange(null)}>
                      Undo change
                    </Button>
                  )}
                </Stack>

                <Typography
                  variant="caption"
                  color={fieldState.error ? "error" : "text.secondary"}
                  sx={{ display: "block", mt: 1 }}
                >
                  {fieldState.error?.message ??
                    "Optional. JPG, PNG or WEBP, up to 5 MB."}
                </Typography>
              </Box>
            )}
          />

          {/* Document */}
          <Controller
            name="document"
            control={control}
            rules={{
              validate: (file) => {
                if (!file) return true;
                if (!ALLOWED_DOCUMENT_TYPES.includes(file.type))
                  return "Use a PDF or Word document";
                if (file.size > MAX_DOCUMENT_SIZE)
                  return "Document must be 10 MB or smaller";
                return true;
              },
            }}
            render={({ field: { onChange }, fieldState }) => (
              <Box>
                <Stack spacing={0.5} sx={{ mb: 2 }}>
                  {sample.documentUrl && (
                    <Typography variant="body2">
                      Current document:{" "}
                      <Link
                        href={sample.documentUrl}
                        target="_blank"
                        rel="noopener noreferrer"
                      >
                        View
                      </Link>
                    </Typography>
                  )}
                  {document && (
                    <Typography variant="body2" color="text.secondary">
                      New document: {document.name}
                    </Typography>
                  )}
                </Stack>

                <Stack direction="row" spacing={2}>
                  <Button component="label" variant="outlined" color="inherit">
                    {sample.documentUrl || document
                      ? "Change document"
                      : "Choose document"}
                    <input
                      hidden
                      type="file"
                      accept={ALLOWED_DOCUMENT_TYPES.join(",")}
                      onChange={(e) => {
                        onChange(e.target.files?.[0] ?? null);
                        e.target.value = "";
                      }}
                    />
                  </Button>

                  {document && (
                    <Button color="inherit" onClick={() => onChange(null)}>
                      Undo change
                    </Button>
                  )}
                </Stack>

                <Typography
                  variant="caption"
                  color={fieldState.error ? "error" : "text.secondary"}
                  sx={{ display: "block", mt: 1 }}
                >
                  {fieldState.error?.message ??
                    "Optional. PDF or Word, up to 10 MB."}
                </Typography>
              </Box>
            )}
          />

          <Stack direction="row" spacing={2}>
            <Button
              type="submit"
              variant="contained"
              size="large"
              disabled={update.isPending}
              startIcon={
                update.isPending && (
                  <CircularProgress size={18} color="inherit" />
                )
              }
              sx={{ flex: 1 }}
            >
              {update.isPending ? "Saving changes" : "Save changes"}
            </Button>

            <Button
              size="large"
              color="inherit"
              variant="outlined"
              onClick={() => navigate(-1)}
              disabled={update.isPending}
            >
              Cancel
            </Button>
          </Stack>
        </Stack>
      </Paper>
    </Container>
  );
}
