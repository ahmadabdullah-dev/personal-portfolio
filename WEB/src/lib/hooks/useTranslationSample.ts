import { useMutation, useQueryClient } from "@tanstack/react-query";
import type { AddTranslationSampleDto } from "../types/translationSample";
import agent from "../api/agent";

export const useAddTranslationSample = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (creds: AddTranslationSampleDto) => {
      const response = await agent.post("/TranslationSample/add-translation-sample", creds, {
        headers: { "Content-Type": "multipart/form-data" },
      });
      return response.data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["translations"] });
    },
  });
};