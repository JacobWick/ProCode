import { useState, useRef } from 'react';
import {
    Box,
    Container,
    Heading,
    VStack,
    Button,
    useColorModeValue,
    useToast,
    Avatar,
    Text,
    HStack,
    Icon,
    Center,
} from '@chakra-ui/react';
import { useNavigate } from 'react-router-dom';
import { uploadProfilePicture } from '../../api.js';
import { DeleteIcon, AttachmentIcon } from '@chakra-ui/icons';

const ChangeProfilePicturePage = () => {
    const navigate = useNavigate();
    const toast = useToast();
    const fileInputRef = useRef(null);
    
    const [selectedFile, setSelectedFile] = useState(null);
    const [preview, setPreview] = useState(null);
    const [isLoading, setIsLoading] = useState(false);
    
    const bgColor = useColorModeValue('gray.50', 'gray.900');
    const cardBg = useColorModeValue('white', 'gray.800');
    const borderColor = useColorModeValue('gray.200', 'gray.700');
    const hoverBg = useColorModeValue('gray.100', 'gray.700');

    const handleFileSelect = (e) => {
        const file = e.target.files?.[0];
        if (!file) return;

        // Walidacja typu pliku
        if (!file.type.startsWith('image/')) {
            toast({
                title: 'Błąd',
                description: 'Plik musi być obrazem',
                status: 'error',
                duration: 3000,
            });
            return;
        }

        // Walidacja rozmiaru (max 5MB)
        if (file.size > 5 * 1024 * 1024) {
            toast({
                title: 'Błąd',
                description: 'Rozmiar pliku nie może przekraczać 5MB',
                status: 'error',
                duration: 3000,
            });
            return;
        }

        setSelectedFile(file);

        // Utwórz podgląd
        const reader = new FileReader();
        reader.onloadend = () => {
            setPreview(reader.result);
        };
        reader.readAsDataURL(file);
    };

    const handleUpload = async () => {
        if (!selectedFile) {
            toast({
                title: 'Błąd',
                description: 'Wybierz plik do przesłania',
                status: 'error',
                duration: 3000,
            });
            return;
        }

        try {
            setIsLoading(true);
            await uploadProfilePicture(selectedFile);

            toast({
                title: 'Sukces',
                description: 'Zdjęcie profilowe zostało zmienione',
                status: 'success',
                duration: 3000,
            });

            setTimeout(() => {
                navigate('/profile');
            }, 500);
        } catch (error) {
            console.error('Błąd przy przesyłaniu zdjęcia:', error);
            toast({
                title: 'Błąd',
                description: error.response?.data?.message || 'Nie udało się zmienić zdjęcia profilowego',
                status: 'error',
                duration: 3000,
            });
        } finally {
            setIsLoading(false);
        }
    };

    const handleCancel = () => {
        navigate('/profile');
    };

    const handleClear = () => {
        setSelectedFile(null);
        setPreview(null);
        if (fileInputRef.current) {
            fileInputRef.current.value = '';
        }
    };

    return (
        <Container maxW="container.sm" py={8}>
            <VStack spacing={8} align="stretch">
                <Box>
                    <Heading mb={2}>Zmień zdjęcie profilowe</Heading>
                    <Text color="gray.500">
                        Przesyłane pliki mogą mieć maksymalnie 5MB
                    </Text>
                </Box>

                {/* Upload Zone */}
                <Box
                    bg={cardBg}
                    border="2px dashed"
                    borderColor={borderColor}
                    borderRadius="lg"
                    p={8}
                    textAlign="center"
                    cursor="pointer"
                    transition="all 0.2s"
                    _hover={{ borderColor: 'blue.500', bg: hoverBg }}
                    onClick={() => fileInputRef.current?.click()}
                >
                    <input
                        ref={fileInputRef}
                        type="file"
                        accept="image/*"
                        onChange={handleFileSelect}
                        style={{ display: 'none' }}
                    />
                    <VStack spacing={3}>
                        <Icon as={AttachmentIcon} w={8} h={8} color="gray.400" />
                        <VStack spacing={1}>
                            <Text fontWeight="semibold">
                                Kliknij aby wybrać plik
                            </Text>
                            <Text fontSize="sm" color="gray.500">
                                lub przeciągnij plik tutaj
                            </Text>
                        </VStack>
                    </VStack>
                </Box>

                {/* Preview */}
                {preview && (
                    <Box bg={cardBg} p={6} borderRadius="lg" textAlign="center">
                        <Text mb={4} fontWeight="semibold">
                            Podgląd
                        </Text>
                        <Center mb={4}>
                            <Avatar
                                size="2xl"
                                src={preview}
                                name="Profile preview"
                            />
                        </Center>
                        {selectedFile && (
                            <Text fontSize="sm" color="gray.500">
                                {selectedFile.name}
                            </Text>
                        )}
                    </Box>
                )}

                {/* Buttons */}
                <HStack spacing={3} justify="flex-end">
                    <Button
                        variant="outline"
                        onClick={handleCancel}
                        isDisabled={isLoading}
                    >
                        Anuluj
                    </Button>

                    {selectedFile && (
                        <Button
                            leftIcon={<DeleteIcon />}
                            variant="outline"
                            colorScheme="red"
                            onClick={handleClear}
                            isDisabled={isLoading}
                        >
                            Wyczyść
                        </Button>
                    )}

                    <Button
                        colorScheme="blue"
                        onClick={handleUpload}
                        isLoading={isLoading}
                        isDisabled={!selectedFile}
                    >
                        Przesyłaj
                    </Button>
                </HStack>
            </VStack>
        </Container>
    );
};

export default ChangeProfilePicturePage;
