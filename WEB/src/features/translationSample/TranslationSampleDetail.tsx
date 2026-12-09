import { useNavigate, useParams } from "react-router";
import {
  Alert,
  Box,
  Button,
  Chip,
  Container,
  Divider,
  Link as MuiLink,
  Skeleton,
  Typography,
} from "@mui/material";
import ArrowBackIcon from "@mui/icons-material/ArrowBack";
import DescriptionOutlinedIcon from "@mui/icons-material/DescriptionOutlined";
import { formatDate } from "../../lib/common";
import { useCurrentUser } from "../../lib/hooks/useUser";
import { useGetTranslationSampleBySlug } from "../../lib/hooks/useTranslation";
import DeleteTranslationSample from "./DeleteTranslation";

const fade =
  "linear-gradient(to top, rgba(8,8,8,0.95) 0%, rgba(8,8,8,0.6) 55%, rgba(8,8,8,0.25) 100%)";

const bodySx = {
  maxWidth: 720,
  fontSize: { xs: 17, md: 18 },
  lineHeight: { xs: "28px", md: "32px" },
  whiteSpace: "pre-wrap",
  overflowWrap: "anywhere",
} as const;

function Section({
  title,
  children,
}: {
  title: string;
  children: React.ReactNode;
}) {
  return (
    <Box component="section" sx={{ mb: "40px" }}>
      <Typography variant="h5" component="h2" sx={{ mb: "12px" }}>
        {title}
      </Typography>
      <Typography component="div" sx={bodySx}>
        {children}
      </Typography>
    </Box>
  );
}

export default function TranslationSampleDetails() {
  const { slug = "" } = useParams<{ slug: string }>();
  const navigate = useNavigate();
  const {
    data: sample,
    isLoading,
    error,
  } = useGetTranslationSampleBySlug(slug);
  const currentUser = useCurrentUser();

  if (isLoading) {
    return (
      <Container maxWidth="md" sx={{ py: "32px" }}>
        <Skeleton
          variant="rectangular"
          sx={{ height: { xs: 220, md: 320 }, mb: "32px" }}
        />
        <Skeleton height={20} />
        <Skeleton height={20} />
        <Skeleton width="80%" height={20} />
      </Container>
    );
  }

  if (error || !sample) {
    return (
      <Container maxWidth="md" sx={{ py: "64px" }}>
        <Alert severity={error ? "error" : "info"} variant="outlined">
          {error
            ? "Couldn't load this translation sample. Refresh the page or try again later."
            : "This translation sample doesn't exist or was removed."}
        </Alert>
      </Container>
    );
  }

  const date = formatDate(sample.completedOn);
  const isAdmin = currentUser.data?.role === "Admin";
  const clientName = sample.isClientConfidential
    ? "Confidential client"
    : sample.client;

  const headerSx = sample.imageUrl
    ? ({
        display: "flex",
        flexDirection: "column",
        justifyContent: "flex-end",
        minHeight: { xs: 220, sm: 280, md: 340 },
        p: { xs: "20px", md: "40px" },
        border: 1,
        borderColor: "divider",
        borderBottom: 3,
        borderBottomColor: "secondary.main",
        bgcolor: "background.paper",
        backgroundImage: `${fade}, url("${sample.imageUrl}")`,
        backgroundSize: "cover",
        backgroundPosition: "center",
      } as const)
    : ({
        pl: { xs: "16px", md: "24px" },
        borderLeft: 3,
        borderColor: "secondary.main",
      } as const);

  const meta: { label: string; value: string }[] = [
    clientName ? { label: "Client", value: clientName } : null,
    sample.industry ? { label: "Industry", value: sample.industry } : null,
    sample.contentType
      ? { label: "Content type", value: sample.contentType }
      : null,
    sample.sourceWordCount
      ? {
          label: "Source word count",
          value: sample.sourceWordCount.toLocaleString(),
        }
      : null,
    date ? { label: "Completed", value: date } : null,
  ].filter((m): m is { label: string; value: string } => m !== null);

  const hasTexts = !!sample.sourceText || !!sample.translatedText;

  return (
    <Container
      component="article"
      maxWidth={hasTexts ? "lg" : "md"}
      sx={{ py: { xs: "16px", md: "24px" }, pb: "80px" }}
    >
      <Button
        color="inherit"
        startIcon={<ArrowBackIcon />}
        onClick={() => navigate(-1)}
        sx={{
          mb: "16px",
          px: 0,
          py: "8px",
          color: "text.secondary",
          "&:hover": { color: "secondary.main", bgcolor: "transparent" },
          "&:focus-visible": {
            outline: "2px solid",
            outlineColor: "secondary.main",
            outlineOffset: 2,
          },
        }}
      >
        Back
      </Button>

      {isAdmin && (
        <Box
          sx={{
            display: "flex",
            alignItems: "center",
            flexWrap: "wrap",
            gap: 1.5,
            mb: "16px",
          }}
        >
          <Button
            variant="outlined"
            onClick={() =>
              navigate(
                `/translation-sample/update/${encodeURIComponent(
                  sample.slug ?? sample.id,
                )}`,
              )
            }
          >
            Update sample
          </Button>

          <DeleteTranslationSample id={sample.id} />

          {!sample.isPublished && (
            <Chip
              label="Draft"
              size="small"
              color="warning"
              variant="outlined"
            />
          )}
          {sample.isFeatured && (
            <Chip
              label="Featured"
              size="small"
              color="secondary"
              variant="outlined"
            />
          )}
        </Box>
      )}

      <Box component="header" sx={{ mb: "32px", ...headerSx }}>
        <Typography
          variant="h3"
          component="h1"
          sx={{
            fontSize: { xs: 28, sm: 36, md: 44 },
            lineHeight: 1.1,
            letterSpacing: "-0.01em",
            wordBreak: "break-word",
            maxWidth: sample.imageUrl ? 640 : undefined,
          }}
        >
          {sample.title}
        </Typography>

        {sample.summary && (
          <Typography
            sx={{
              mt: "12px",
              maxWidth: 640,
              fontSize: { xs: 16, md: 18 },
              color: sample.imageUrl
                ? "rgba(255,255,255,0.85)"
                : "text.secondary",
            }}
          >
            {sample.summary}
          </Typography>
        )}
      </Box>

      {meta.length > 0 && (
        <Box
          component="dl"
          sx={{
            display: "grid",
            gridTemplateColumns: {
              xs: "1fr 1fr",
              md: "repeat(auto-fit, minmax(160px, 1fr))",
            },
            gap: "16px 24px",
            m: 0,
            mb: "32px",
            pb: "24px",
            borderBottom: 1,
            borderColor: "divider",
          }}
        >
          {meta.map(({ label, value }) => (
            <Box key={label}>
              <Typography
                component="dt"
                sx={{ fontSize: 13, color: "text.secondary" }}
              >
                {label}
              </Typography>
              <Typography component="dd" sx={{ m: 0, fontSize: 16 }}>
                {value}
              </Typography>
            </Box>
          ))}
        </Box>
      )}

      {sample.clientTestimonial && (
        <Box
          component="blockquote"
          sx={{
            m: 0,
            mb: "40px",
            pl: { xs: "16px", md: "24px" },
            borderLeft: 3,
            borderColor: "secondary.main",
            maxWidth: 720,
            fontSize: { xs: 18, md: 20 },
            lineHeight: 1.5,
            fontStyle: "italic",
          }}
        >
          {sample.clientTestimonial}
          {clientName && (
            <Typography
              component="footer"
              sx={{
                mt: "8px",
                fontSize: 14,
                fontStyle: "normal",
                color: "text.secondary",
              }}
            >
              {clientName}
            </Typography>
          )}
        </Box>
      )}

      {sample.challenges && (
        <Section title="Challenges">{sample.challenges}</Section>
      )}

      {sample.approach && <Section title="Approach">{sample.approach}</Section>}

      {hasTexts && (
        <Box component="section" sx={{ mb: "40px" }}>
          <Typography variant="h5" component="h2" sx={{ mb: "16px" }}>
            Source and translation
          </Typography>
          <Box
            sx={{
              display: "grid",
              gridTemplateColumns: { xs: "1fr", md: "1fr 1fr" },
              border: 1,
              borderColor: "divider",
            }}
          >
            <Box
              sx={{
                p: { xs: "16px", md: "24px" },
                borderRight: { md: 1 },
                borderBottom: { xs: 1, md: 0 },
                borderColor: "divider",
              }}
            >
              <Typography
                component="h3"
                sx={{ mb: "12px", fontSize: 14, color: "text.secondary" }}
              >
                Source text
              </Typography>
              <Typography
                component="div"
                sx={{ ...bodySx, fontSize: 16, lineHeight: "26px" }}
              >
                {sample.sourceText || "Not provided."}
              </Typography>
            </Box>
            <Box sx={{ p: { xs: "16px", md: "24px" } }}>
              <Typography
                component="h3"
                sx={{ mb: "12px", fontSize: 14, color: "text.secondary" }}
              >
                Translation
              </Typography>
              <Typography
                component="div"
                sx={{ ...bodySx, fontSize: 16, lineHeight: "26px" }}
              >
                {sample.translatedText || "Not provided."}
              </Typography>
            </Box>
          </Box>
        </Box>
      )}

      {sample.documentUrl && (
        <>
          <Divider sx={{ mb: "24px" }} />
          <Button
            component={MuiLink}
            href={sample.documentUrl}
            target="_blank"
            rel="noopener noreferrer"
            variant="outlined"
            startIcon={<DescriptionOutlinedIcon />}
          >
            Download full document
          </Button>
        </>
      )}
    </Container>
  );
}
