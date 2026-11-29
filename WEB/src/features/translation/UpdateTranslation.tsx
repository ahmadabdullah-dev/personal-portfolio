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
  Paper,
  Stack,
  Switch,
  TextField,
  Typography,
} from "@mui/material";
import {
useGetTranslationBySlug,
    useUpdateTranslation,
} from "../../lib/hooks/useTranslation";

const MAX_IMAGE_SIZE = 5 * 1024 * 1024;
const ALLOWED_TYPES = ["image/jpeg", "image/png", "image/webp"];
const SLUG_PATTERN = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;

type FormValues = {
  language: string;
  languageCode: string;
  sourceLanguage: string;
  slug: string;
  tagline: string;
  description: string;
  pricePerWord: number | null;
  currency: string;
  priceNote: string;
  isPublished: boolean;
  isFeatured: boolean;
  displayOrder: number;
  image: File | null; // only set when a new image is picked
};

const emptyToUndefined = (value?: string | null) => {
  const trimmed = value?.trim();
  return trimmed ? trimmed : undefined;
};

export default function UpdateTranslation() {
  const { slug = "" } = useParams<{ slug: string }>();
  const navigate = useNavigate();
  const { data: translation, isLoading } = useGetTranslationBySlug(slug);
  const update = useUpdateTranslation();

  const { control, handleSubmit } = useForm<FormValues>({
    values: translation && {
      language: translation.language ?? "",
      languageCode: translation.languageCode ?? "",
      sourceLanguage: translation.sourceLanguage ?? "",
      slug: translation.slug ?? "",
      tagline: translation.tagline ?? "",
      description: translation.description ?? "",
      pricePerWord: translation.pricePerWord ?? null,
      currency: translation.currency ?? "",
      priceNote: translation.priceNote ?? "",
      isPublished: translation.isPublished,
      isFeatured: translation.isFeatured,
      displayOrder: translation.displayOrder,
      image: null,
    },
    resetOptions: { keepDirtyValues: true },
  });

  const image = useWatch({ control, name: "image" });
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
    if (!translation?.id) return;

    update.mutate(
      {
        id: translation.id,
        language: values.language.trim(),
        languageCode: emptyToUndefined(values.languageCode),
        sourceLanguage: values.sourceLanguage.trim(),
        slug: emptyToUndefined(values.slug),
        tagline: emptyToUndefined(values.tagline),
        description: emptyToUndefined(values.description),
        pricePerWord: values.pricePerWord ?? undefined,
        currency: emptyToUndefined(values.currency),
        priceNote: emptyToUndefined(values.priceNote),
        isPublished: values.isPublished,
        isFeatured: values.isFeatured,
        displayOrder: values.displayOrder,
        image: values.image ?? undefined,
      },
      {
        onSuccess: () =>
          navigate(`/translation/${encodeURIComponent(translation.slug!)}`),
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

  if (!translation) {
    return (
      <Container maxWidth="sm" sx={{ py: 8 }}>
        <Alert severity="info" variant="outlined">
          This translation doesn't exist or was removed.
        </Alert>
      </Container>
    );
  }

  return (
    <Container maxWidth="sm" sx={{ py: 8 }}>
      <Typography variant="h3" sx={{ mb: 4 }}>
        Update translation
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

          <Stack direction={{ xs: "column", sm: "row" }} spacing={3}>
            <Controller
              name="language"
              control={control}
              rules={{
                required: "Language is required",
                maxLength: {
                  value: 100,
                  message: "Use 100 characters or fewer",
                },
              }}
              render={({ field, fieldState }) => (
                <TextField
                  {...field}
                  label="Language"
                  fullWidth
                  error={!!fieldState.error}
                  helperText={fieldState.error?.message ?? "e.g. Turkish"}
                />
              )}
            />

            <Controller
              name="languageCode"
              control={control}
              rules={{
                maxLength: {
                  value: 10,
                  message: "Use 10 characters or fewer",
                },
              }}
              render={({ field, fieldState }) => (
                <TextField
                  {...field}
                  label="Language code"
                  fullWidth
                  error={!!fieldState.error}
                  helperText={fieldState.error?.message ?? "e.g. tr"}
                />
              )}
            />
          </Stack>

          <Controller
            name="sourceLanguage"
            control={control}
            rules={{
              required: "Source language is required",
              maxLength: { value: 100, message: "Use 100 characters or fewer" },
            }}
            render={({ field, fieldState }) => (
              <TextField
                {...field}
                label="Source language"
                fullWidth
                error={!!fieldState.error}
                helperText={fieldState.error?.message ?? "e.g. English"}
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
                  "Optional. e.g. english-to-turkish"
                }
              />
            )}
          />

          <Controller
            name="tagline"
            control={control}
            rules={{
              maxLength: { value: 250, message: "Use 250 characters or fewer" },
            }}
            render={({ field, fieldState }) => (
              <TextField
                {...field}
                label="Tagline"
                fullWidth
                error={!!fieldState.error}
                helperText={fieldState.error?.message}
              />
            )}
          />

          <Controller
            name="description"
            control={control}
            render={({ field, fieldState }) => (
              <TextField
                {...field}
                label="Description"
                fullWidth
                multiline
                minRows={5}
                error={!!fieldState.error}
                helperText={fieldState.error?.message}
              />
            )}
          />

          <Stack direction={{ xs: "column", sm: "row" }} spacing={3}>
            <Controller
              name="pricePerWord"
              control={control}
              rules={{
                min: { value: 0, message: "Price cannot be negative" },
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
                  label="Price per word"
                  type="number"
                  fullWidth
                  slotProps={{ htmlInput: { min: 0, step: "0.001" } }}
                  error={!!fieldState.error}
                  helperText={fieldState.error?.message}
                />
              )}
            />

            <Controller
              name="currency"
              control={control}
              rules={{
                maxLength: { value: 10, message: "Use 10 characters or fewer" },
              }}
              render={({ field, fieldState }) => (
                <TextField
                  {...field}
                  label="Currency"
                  fullWidth
                  error={!!fieldState.error}
                  helperText={fieldState.error?.message ?? "e.g. USD"}
                />
              )}
            />
          </Stack>

          <Controller
            name="priceNote"
            control={control}
            rules={{
              maxLength: { value: 250, message: "Use 250 characters or fewer" },
            }}
            render={({ field, fieldState }) => (
              <TextField
                {...field}
                label="Price note"
                fullWidth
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

          <Controller
            name="image"
            control={control}
            rules={{
              validate: (file) => {
                if (!file) return true;
                if (!ALLOWED_TYPES.includes(file.type))
                  return "Use a JPG, PNG or WEBP image";
                if (file.size > MAX_IMAGE_SIZE)
                  return "Image must be 5 MB or smaller";
                return true;
              },
            }}
            render={({ field: { onChange }, fieldState }) => (
              <Box>
                {(translation.imageUrl || preview) && (
                  <Stack direction="row" spacing={2} sx={{ mb: 2 }}>
                    {[
                      { label: "Current image", src: translation.imageUrl },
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
                    {translation.imageUrl || preview
                      ? "Change image"
                      : "Choose image"}
                    <input
                      hidden
                      type="file"
                      accept={ALLOWED_TYPES.join(",")}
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
